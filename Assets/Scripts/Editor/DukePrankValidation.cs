using System;
using System.IO;
using GameNet.Gameplay;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
[InitializeOnLoad]
public static class DukePrankValidation
{
 static double mark; static int step; static Vector3 before; static int pathIndex;
 static DukePrankValidation(){if(SessionState.GetBool("DukePrankTest",false)){mark=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;}}
 public static void Run(){
 var c=AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Animation/Duke/clips/Duke.controller");
 string[] paths={"一阶段","二阶段","三阶段"};
 for(int i=0;i<3;i++) {string name="Angry"+(i+1);var machine=c.layers[0].stateMachine;AnimatorState state=null;foreach(var child in machine.states)if(child.state.name==name)state=child.state;
 if(state==null)state=machine.AddState(name);state.motion=AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Animation/Duke/angry/"+paths[i]+".anim");if(state.motion==null)throw new Exception("Missing anger clip");}
 EditorUtility.SetDirty(c);AssetDatabase.SaveAssets();
 EditorSceneManager.OpenScene("Assets/Scenes/第一关.unity");
 SessionState.SetBool("DukePrankTest",true);EditorApplication.isPlaying=true;
 }
 static void Check(bool ok,string name){File.AppendAllText("Library/duke-prank-test.txt",(ok?"PASS ":"FAIL ")+name+"\n");if(!ok)throw new Exception(name);}
 static void Tick(){if(!EditorApplication.isPlaying)return;try{
 if(EditorApplication.timeSinceStartup-mark>90)throw new Exception("Timed out");
 var d=UnityEngine.Object.FindObjectOfType<DukePatroller>();var g=UnityEngine.Object.FindObjectOfType<VillaDuoGameplay>();var a=UnityEngine.Object.FindObjectOfType<HomeownerAngerSystem>();
 if(d==null||g==null||a==null||!d.IsReady||Time.time<18 || (step==0 && (d.IsActing || !d.CanReactToPrank)))return;
 if(step==0){File.WriteAllText("Library/duke-prank-test.txt","");
 foreach(float n in new[]{24f,25f,49f,50f,74f,75f,100f}){a.SetAnger(n);Check(a.GetCurrentStage()==(n<25?AngerStage.Calm:n<50?AngerStage.Annoyed:n<75?AngerStage.Angry:AngerStage.Furious),"Stage boundary "+n);}
 before=d.transform.position;pathIndex=(int)typeof(DukePatroller).GetField("_activePathIndex",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(d);
 var prankType=typeof(VillaDuoGameplay).GetNestedType("Prank",System.Reflection.BindingFlags.NonPublic);
 var prank=Activator.CreateInstance(prankType);prankType.GetField("point").SetValue(prank,d.ImageNorm);prankType.GetField("item").SetValue(prank,"道具栏/道具_垃圾袋");prankType.GetField("id").SetValue(prank,"bag0");
 ((System.Collections.IList)typeof(VillaDuoGameplay).GetField("_pranks",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(g)).Add(prank);
 typeof(VillaDuoGameplay).GetMethod("CheckPranks",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(g,null);
 Check(g.Score==15,"Placed prop proximity triggers once");
 for(int i=1;i<4;i++)Check(g.TriggerPrank("bag"+i,"道具栏/道具_垃圾袋"),"Garbage +15");
 Check(g.Score==60,"Four bags =60");Check(!g.TriggerPrank("bag0","道具栏/道具_垃圾袋"),"Duplicate ignored");Check(!g.TriggerPrank("extra","道具栏/道具_垃圾袋"),"Fifth bag rejected");
 Check(g.TriggerPrank("banana","道具栏/道具_香蕉皮")&&g.Score==80,"Banana +20");Check(d.IsReacting,"Patrol interrupted");step++;mark=EditorApplication.timeSinceStartup;
 }else if(step==1 && EditorApplication.timeSinceStartup-mark>1){Check(pathIndex==(int)typeof(DukePatroller).GetField("_activePathIndex",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(d),"Walking waypoint preserved during interruption");Check(Vector3.Distance(before,d.transform.position)<.0001f,"No movement or teleport during reaction");var cover=GameObject.Find("未达成怒气遮盖").GetComponent<RectTransform>(); Check(Mathf.Abs(cover.anchorMin.x-.8f)<.001f,"Unreached20% is covered at score80");Check(d.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Angry2"),"80% plays second animation");ScreenCapture.CaptureScreenshot("Library/duke-anger80.png",2);step++;}
 else if(step==2 && !d.IsReacting){Check(g.TriggerPrank("glue","胶水")&&g.Score==100&&a.CurrentAnger==100,"Glue +20, total100 and HUD data source");Check(!g.TriggerPrank("glue","胶水"),"Glue once only");step++;mark=EditorApplication.timeSinceStartup;}
 else if(step==3 && EditorApplication.timeSinceStartup-mark>4){Check(!d.IsReacting,"Patrol resumes after reaction");
 var ui=UnityEngine.Object.FindObjectOfType<GameNet.UI.HomeownerAngerUI>();var fill=(UnityEngine.UI.Image)typeof(GameNet.UI.HomeownerAngerUI).GetField("fillImage",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(ui);
 Check(Mathf.Abs(fill.fillAmount-1)<.001f,"HUD fill follows score to100%");Finish(0);}
 }catch(Exception e){File.AppendAllText("Library/duke-prank-test.txt","FAIL "+e+"\n");Finish(1);}}
 static void Finish(int code){SessionState.SetBool("DukePrankTest",false);EditorApplication.Exit(code);}
}
