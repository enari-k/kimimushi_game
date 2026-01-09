# 君をむしばむこの力で

**「強さ」を得る代償は、彼女の命。**

主人公が振るう力の代償がヒロインを蝕んでいく、RPG＋ノベルのハイブリッド・アドベンチャーゲームです。

[![Unityroom](https://img.shields.io/badge/Unityroom-Play_Now-E21D54?style=for-the-badge&logo=unity&logoColor=white)](https://unityroom.com/games/kimimushi)
[![Zenn](https://img.shields.io/badge/Zenn-Technical_Article-3EA8FF?style=for-the-badge&logo=zenn&logoColor=white)](https://zenn.dev/enari_k/articles/13c43fc9d2b215)

---

## 📌 ゲームコンセプト
本作は、バトル中のプレイヤーの選択が直接物語の結末を左右する**代償システム**を軸にしています。

* **力と命のジレンマ:** 強力な強化技を使用するたびに、ヒロインの寿命（ステータス）が削られ、エンディングが分岐します。
* **ハイブリッド形式:** 戦略性が求められる「RPGパート」と、情緒的な「ノベルパート」がシームレスに展開されます。

## 🛠 技術的なこだわり：ステートマシンによる柔軟な設計
RPGとノベルという、異なる性質のシステムを安定して動作させるため、**ステートパターン**を全面的に採用しています。

* **拡張性の確保:** 状態遷移を独立させることで、新しいギミックやイベントの追加が容易な構造を実現しました。
* **堅牢なロジック:** 複雑なフラグ管理に頼らず、現在の状態を明確に定義することで、バグの少ないゲーム進行を可能にしています。

> [!NOTE]
> 技術的な詳細については、Zennの記事[Unityでステートマシンを活用してRPGゲームを作ってみた](https://zenn.dev/enari_k/articles/13c43fc9d2b215)にて解説しています。

## 🎮 プレイ方法
以下のリンクから、ブラウザ上ですぐにプレイ可能です。
* 👉 **[Unityroom でプレイする](https://unityroom.com/games/kimimushi)**

## 🛠 使用技術
| 項目 | 使用技術 |
| :--- | :--- |
| **Engine** | Unity 2022.3 (URP) |
| **Language** | C# |
| **Architecture** | State Pattern / ScriptableObject |

---
Developed by **[enari-K](https://github.com/enari-K)**
