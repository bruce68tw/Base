# BaseAI 靜態服務

資料更新日期：2026-11-27

| 類別名稱 | 用途說明 |
| --- | --- |
| [_Llm](../Services/_Llm.cs) | 讀取 JSON 提問檔並轉成 LlmAskDto，讀取或反序列化失敗時記錄並回傳 null。 |
| [_Voice](../Services/_Voice.cs) | 驗證完整 WAV、封裝明確規格的裸 PCM，並透過 FFmpeg 將壓縮音訊轉成 WAV。 |
| [_VoiceProg](../Services/_VoiceProg.cs) | 產生語音動作與功能辨識、查詢欄位語意對應的兩階段提示詞。 |

- `_Voice` 的壓縮音訊轉換依賴部署環境中的 FFmpeg，不會自動安裝。
