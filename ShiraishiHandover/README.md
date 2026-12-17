# 白石の追加・更新分だけの受け渡しパッケージ

作り方：白石の作業コピー（2026-12-17 に受け取った ZIP）と現行 main（e7a2192）を全件照合し、
「main に無い新規」と「main にあるが中身が新しい更新版」だけを抜いたもの。
既存の部屋プレハブの作り替え（BigRoom 等の同名ファイルの変更）は含まない。それは復旧ブランチ
`shiraishi-recovery-1217` と ZIP 原本側にある。

## 01_new/ — main に存在しない新規（2件、.meta 付き）
そのままプロジェクトの同じ場所に入れれば使える（GUID は main と重複しないことを確認済み）。
- Assets/Scenes/Nakada/MapCreate.unity
- Assets/Sprites/UI_Old/selectedItemSlot.png

注記：MapCreate.unity の参照で main にも本パッケージにも無い GUID が 4 件ある。
白石の手元にしか無いアセットを指している可能性があり、開くと Missing になる箇所が出るかもしれない。

## 02_updated/ — main に同物があるが、白石側が新しい（14件）
main 側の置き場所（パス）に合わせて配置してあるので、そのまま上書きすると main 側が白石版になる。
.meta は main 側のものをそのまま使う前提で、同梱していない（GUID は同一）。
| 白石側の場所 | main 側の場所（＝このパッケージの配置） |
|---|---|
| Assets/DMDungeonGenerator/DemoData/Nakada/NULLDoor.prefab | Assets/DMDungeonGenerator/DemoData/UsePrefabs/NULLDoor.prefab |
| Assets/DMDungeonGenerator/DemoData/Nakada/OriginalRoom/MediumRoom.prefab | Assets/DMDungeonGenerator/DemoData/UsePrefabs/Resources/OriginalRooms/MediumRoom.prefab |
| Assets/DMDungeonGenerator/DemoData/Nakada/OriginalRoom/MediumRoom2.prefab | Assets/DMDungeonGenerator/DemoData/UsePrefabs/Resources/OriginalRooms/MediumRoom2.prefab |
| Assets/DMDungeonGenerator/DemoData/Nakada/OriginalRoom/RoundRoom2.prefab | Assets/DMDungeonGenerator/DemoData/UsePrefabs/Resources/OriginalRooms/RoundRoom2.prefab |
| Assets/DMDungeonGenerator/DemoData/Nakada/OriginalRoom/RoundRoom3.prefab | Assets/DMDungeonGenerator/DemoData/UsePrefabs/Resources/OriginalRooms/RoundRoom3.prefab |
| Assets/DMDungeonGenerator/DemoData/Nakada/OriginalRoom/SmallRoom.prefab | Assets/DMDungeonGenerator/DemoData/UsePrefabs/Resources/OriginalRooms/SmallRoom.prefab |
| Assets/DMDungeonGenerator/DemoData/Nakada/OriginalRoom/SmallRoom1.prefab | Assets/DMDungeonGenerator/DemoData/UsePrefabs/Resources/OriginalRooms/SmallRoom1.prefab |
| Assets/DMDungeonGenerator/DemoData/Nakada/test.asset | Assets/DMDungeonGenerator/DemoData/UsePrefabs/test.asset |
| Assets/DMDungeonGenerator/DemoData/Rooms/Parts/Floor.prefab | Assets/DMDungeonGenerator/DemoData/UsePrefabs/Parts/Floor.prefab |
| Assets/DMDungeonGenerator/DemoData/Rooms/Parts/RoundWall.prefab | Assets/DMDungeonGenerator/DemoData/UsePrefabs/Parts/RoundWall.prefab |
| Assets/DMDungeonGenerator/DemoData/Rooms/Parts/Stairs.prefab | Assets/DMDungeonGenerator/DemoData/UsePrefabs/Parts/Stairs.prefab |
| Assets/DMDungeonGenerator/DemoData/Rooms/Parts/Wall.prefab | Assets/DMDungeonGenerator/DemoData/UsePrefabs/Parts/Wall.prefab |
| Assets/Prefab/Player.prefab | Assets/Prefab/PlayerBase.prefab |
| Assets/Scripts/Enemy/EnemyAI/EnemyBrain.cs | Assets/Scripts/Enemy/EnemyAI/Core/EnemyBrain.cs |

## 参考：照合したが「同一」だったもの（64件）
竹・植物まわりのテクスチャ／プレハブ、マテリアル等は、PR #88 で main のバックアップ場所
（Assets/Models/Models_Backup、Assets/_BackupImport 等）に取り込み済みで、中身も白石側と同一だった。
受け渡しは不要。
