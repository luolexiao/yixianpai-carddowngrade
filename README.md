# 卡牌降级（com.lejiu.carddowngrade）

你还在因为对手的卡牌样式比你的高级而羡慕吗？
拒绝绘卷炫耀从你他做起
订阅该mod后，备战阶段与战斗阶段时其它道友的卡牌样式均会被降级为基础样式
而你！保持不变
当然我保留了一部分，以告诉你mod正在生效😋(战绩页面正常显示)

## 用法

- 装上即默认生效，没有配置项，也不占用热键。

## 覆盖范围

- 斗法阶段战场上的敌方卡牌（`BattleCharacterUI.battleCardItems`）
- 备战阶段点开对手信息时的敌方卡牌（`OpponentInfoPanel`）
- 卡面强制使用基础立绘（`skinId = 0`），皮肤字典不参与渲染
- 皮肤框、发光材质、特殊皮肤动画一并消失
- 保留卡牌自身的变体/重绘 `overrideCardSprite`（例如澄心、双卡面等基础卡面变体）
- 自己一侧的卡面皮肤不受影响
- 战绩页面不处理，照常显示原卡面
- 观战 / 回放里自己不在场时不做处理

## 实现方式

- `BattleCharacterUI.PostProcessName` 的 Postfix：在每侧卡牌初始化前确认该侧是不是敌方
- `OpponentInfoPanel.Refresh` 的 Prefix / Postfix：对手信息面板刷新期间，里面的卡也按敌方处理
- `CardItem.ApplyCardFace` 的 Prefix：敌方卡调用时把参数里的 `skinId` 改 0、`cardSkins` 清空，
  然后继续执行原方法；原方法内部会重新加载基础立绘并跳过皮肤特效
- 每帧再从 `BattleManager.Instance.allBattleExecuters` 同步一次敌方卡牌集合

## 已知限制

- 未实机验收。如果仍看到敌方皮肤卡面，请说明是哪个界面。
- 卡牌皮肤之外的角色技能特效、飘字等不处理。

## 0.3.2

- 去掉 `%TEMP%\carddowngrade-diag.log` 调试文件日志和常驻的 `Debug.Log`
- 只保留管理器日志中的加载/停用与钩子失败提示

## 编 / 测 / 校验

本仓库是完整源码；构建时把官方 SDK 仓库放在同级目录（默认 `..\yixianpai-mod-sdk`，
也可以用 `YX_SDK_DIR` / `YX_REFS` 指定），并按 SDK README 生成一次 `refs\`：

```bash
dotnet build CardDowngrade.csproj -c Release
dotnet test  tests\CardDowngrade.Tests.csproj
..\yixianpai-mod-sdk\tools\yx-patch.exe check plugins\CardDowngrade.dll
..\yixianpai-mod-sdk\tools\yx-patch.exe pack .
```
