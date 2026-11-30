---
name: 0-create-crud-auth
description: 在指定 MVC 專案產生 XpUser、XpRole、XpProg 三組 CRUD；標準版複製 DemoAdm Controller，非標準版複製 DbAdm 相關程式。
---

# 產生權限資料維護 CRUD

## 工作範圍

- 固定產生使用者資料維護 `XpUser`、角色維護 `XpRole`、系統功能維護 `XpProg`，皆包含查詢、新增、修改、刪除。
- 保留來源程式的 `XpUserRole` 使用者角色關聯與 `XpRoleProg` 角色功能權限維護，不處理選單。

## 專案與參考來源

- 從 Codex 專案清單定位目標專案、DemoAdm 與 DbAdm，使用各專案第一個來源資料夾，不寫死本機路徑。
- 先讀取目標專案的 `AGENTS.md`，再讀取 `../../coding-rules.md`，依任務載入對應規則。
- 先讀取 `../../how-ref-file.md`，依其中規則解析參考檔案簡寫；找不到來源時先查實際目錄，仍無法定位才補問。

## 提問順序

- 依下列順序一次問一題；沿用使用者已明確提供的答案，不重複詢問。

### 1. 要產生到哪個 MVC 專案？

- 確認該專案存在於 Codex 專案清單；不存在時請使用者重填。
- 不以目前工作目錄自動代替使用者選擇。

### 2. XpUser 是否只包含 Id、Name、Account、Pwd、Status 這五個欄位？

- 回答是：採標準版；回答否：採非標準版。
- 只依此答案選擇來源，不要求比對其他資料表結構，也不追加客製欄位問卷。

### 3. XpUser.DeptId 是否為必填？

- 只有標準版才詢問。
- 回答是時，設定 `new XgUserRead().ReadA(this, true)`。
- 回答否時，設定 `new XgUserRead().ReadA(this, false)`。
- 此答案只控制 `ReadA` 的第 2 個參數，不改變第 2 題的版本選擇。

## 標準版

- 直接複製 `DemoAdm/Controller/XpUser`、`DemoAdm/Controller/XpRole`、`DemoAdm/Controller/XpProg` 至目標專案的同名 Controller 路徑。
- 將來源 namespace 與引用來源專案 namespace 的 using 改為目標專案 namespace。
- 依第 3 題答案修改 XpUser Controller 的 `XgUserRead().ReadA(this, xxx)` 第 2 個參數。
- 除 namespace 與上述參數外，保留來源程式，不另建 Service、View 或 TypeScript。

## 非標準版

- 直接複製 DbAdm 的 `XpUser`、`XpRole`、`XpProg` 相關 Controller、Service、View、TypeScript，保留原相對路徑。
- 依三個 Controller 的實際引用與功能目錄確認檔案範圍，包含既有查詢與編輯 Service、View 及局部 View；來源未使用本機 Service 時不額外建立。
- Controller 來源為 `DbAdm/Controller/XpUser`、`DbAdm/Controller/XpRole`、`DbAdm/Controller/XpProg`。
- Service 來源為 `Services/` 下各功能實際使用的檔案；View 來源為 `Views/XpUser/`、`Views/XpRole/`、`Views/XpProg/`；TypeScript 來源為 `DbAdm/ts/XpUser`、`DbAdm/ts/XpRole`、`DbAdm/ts/XpProg`。
- 將複製檔案中的來源 namespace 及其引用改為目標專案 namespace，包括 C# using 與 Razor 的 namespace 引用。
- 除 namespace 外，保留來源欄位、查詢、儲存及前端邏輯，不自行增刪欄位或重新設計 CRUD。

## 寫入與驗證

- 寫入前讀取 `../../gen-crud-file-rules.md`，依其中規則備份、寫入與驗證檔案。
