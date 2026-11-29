Mona 拖地待机动画（侧向）

资源：MonaMop.prefab、MonaMop.controller、MopLeft.anim、Frames下12张透明PNG。
把MonaMop.prefab放入需要的角色视觉层；默认循环播放MopLeft。动画绑定同一物体的SpriteRenderer.m_Sprite，不包含位移曲线。
程序只在动作切换时调用：animator.Play("MopLeft", 0, 0f); animator.speed = 1f;
停止走路时仍应让此待机动画继续播放。此交付不自动修改现有Mona行走控制器或第一关行为逻辑。

12帧，每帧125ms，整轮1.5秒；第10帧闭眼、第11帧睁眼。
1024×1024完整RGBA，PPU1024，Full Rect，Bilinear，无压缩、无MipMap。
脚底支点采用左上像素(630,948)，Unity左下归一化(0.615234375,0.07421875)。同一整画布1世界单位，实际房间显示比例由接入者确定。

版本：高清母稿重建后的袖口后片遮挡修订（2026-11-29）。袖根接衣身、袖口随上臂形变；翻到背面的末端被上臂遮住，正面波浪花边保留。
Frames内容与本次桌面成品逐字节一致。Timing.json记录时序、定位、各帧SHA256和原动作参数。
可编辑1254×1254原生分层稿在仓库ArtSources/MonaMop/MonaMop.ora。
验证：Tools > Mona > Validate Mop Animation；批处理入口MonaMopValidation.Run。中文验证记录见根目录MONA_MOP_VALIDATION.md。
