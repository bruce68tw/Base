# BaseFlow 列舉與常數

資料更新日期：2026-11-27

| 類別名稱 | 用途說明 |
| --- | --- |
| [FlowBackTypeEnum](../Enums/FlowBackTypeEnum.cs) | 定義結束流程、回第一關與回上一關的退回方式代碼。 |
| [FlowStatusEstr](../Enums/FlowStatusEstr.cs) | 簽核流程整體的狀態代碼。 |
| [LineOpEstr](../Enums/LineOpEstr.cs) | 簽核流程連線條件的比較運算代碼。 |
| [NodeTypeEstr](../Enums/NodeTypeEstr.cs) | 簽核流程節點的種類代碼。 |
| [SignerTypeEstr](../Enums/SignerTypeEstr.cs) | 簽核對象的指定方式代碼。 |
| [SignStatusEstr](../Enums/SignStatusEstr.cs) | 個別簽核紀錄的狀態代碼。 |

- `FlowBackTypeEnum` 保留退回方式代碼；目前簽核處理另使用全域退回設定，不因列舉存在推定所有選項均被採用。
