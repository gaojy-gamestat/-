# 杜克巡逻与整蛊怒气联调（2026-11-30）

## 已接入第一关
- 保留现有绕障巡逻与门口过渡。整蛊反应暂停巡逻计时、移动及路点推进，播放3秒后恢复原动画和原路点；不重新初始化路线、不传送到站点。
- Oscar：2个垃圾袋+香蕉皮；Felix：2个垃圾袋+胶水。点击背包选道具，Oscar按E，Felix按右Shift布置。
- 四个房间各放一个垃圾袋；重复或房间外布置不会消耗垃圾袋。香蕉皮、胶水沿巡逻路线布置。
- 杜克走近道具、处于同块地板且中间没有阻挡时触发。每份道具只计一次；垃圾袋最多4份，每份15分；香蕉皮、胶水各一次20分。100分显示通关。
- 计分统一入口：VillaDuoGameplay.TriggerPrank；动画入口：DukePatroller.ReactToPrank。
- 三段动画：<40% Angry1；40–79% Angry2；80–100% Angry3，引用工程原有三个序列帧剪辑。
- 怒气等于累计整蛊得分；取消进食/睡觉自动减值。沿用现有HomeownerAngerSystem和HomeownerAngerUI，按原条形美术内槽校准遮盖，未达成部分置暗，阈值文字更新为三段。
- 胶水没有现成美术文件，使用文字道具图标，待美术替换。未更改其他人物动画、房屋、Camera、MainMenu或Relay架构。

## 验证
PASS Unity编译及原第一关Editor Play。
PASS 新放置道具的接近检测调用整蛊事件并计分。
PASS 39/40/79/80/100阈值、4×15+20+20=100、重复触发和第5个垃圾袋不加分。
PASS 反应期间位置不变，80分实际Animator播放Angry3，反应结束恢复巡逻。
PASS 进度条80分时未达成20%遮盖，100分fillAmount=1，实际Game截图已检查。
PASS 正常速度两轮巡逻约179.73秒；12次门口过渡；临时厨房障碍绕行测试；错误0。
NOT_VERIFIED 双实例联机、六个道具从键盘布置到通关的完整人工操作。

测试入口：DukePrankValidation.Run、DukeRouteValidation.Run（独立启动Editor，测试结束会退出）。
记录：Library/duke-prank-test.txt、Library/duke-route-result.txt；截图：Library/duke-anger80.png。
