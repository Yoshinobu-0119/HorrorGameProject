# 白石デザイン復旧メモ

基点: `origin/main` `e7a2192`、作業ブランチ: `shiraishi-recovery-1217`。設計原本は調査 ZIP の `shiraishi-copy/Assets`。Unity Editor と FBX の実体はこの環境で使用していない。

## 移植と GUID 変換

下表のパスは `Assets/` 以下。設計 YAML 29 件は ZIP 原本を採用し、同じパスに既存 `.meta` がある場合は main の `.meta` を保持した。ZIP に残る衝突マーカー 15 箇所は後述のように解消した。表の記号は次の GUID 変換を表す。各変換は該当ファイルの GUID 参照文字列だけに適用した。

| 記号 | 変換前 → 変換後 | 理由 |
| --- | --- | --- |
| F | `b1bfe8b431116284abfeac5fe7743177` → `88ba0b81df77ca64aba482c94bddf44d` | ZIP の `Rooms/Parts/Floor` は main の同 GUID の `UsePrefabs/Parts/Floor` と構造が異なる。ZIP とバイト一致する `_BackupImport/.../Rooms/Parts/Floor` を参照。 |
| W | `0f700cdfdabe0c14d86511c8aa0a65f3` → `5aaec58952f7e1044b0cdafbe5446bcb` | ZIP の `Rooms/Parts/Wall` と main の `UsePrefabs/Parts/Wall` は構造が異なる。ZIP とバイト一致する `_BackupImport/.../Rooms/Parts/Wall` を参照。 |
| S | `4cb9e57ad9719f04eb4a7e1a57af960a` → `1eed53db1692c214fb8fa2d4d7ab35b5` | ZIP の `Rooms/Parts/Stairs` と main の `UsePrefabs/Parts/Stairs` は構造が異なる。ZIP とバイト一致する `_BackupImport/.../Rooms/Parts/Stairs` を参照。 |
| R | `235e996ff74dd9149b87b2af83a4ab88` → `77f422e68244f944e9bd3f05c51d2049` | ZIP の `Rooms/Parts/RoundWall` と main の `UsePrefabs/Parts/RoundWall` は構造が異なる。ZIP とバイト一致する `_BackupImport/.../Rooms/Parts/RoundWall` を参照。 |
| D | `6f4acab1e5ab978448fc85d88ed0b7a3` → `4c678e873720dc740a8c6f02686d02bf` | ZIP で `Rooms/Parts/Doorway` を指す GUID は main では `UsePrefabs/Parts/Doorway` の GUID。ZIP の部屋用 Doorway 本体を同じパスへ配置し、main の `.meta` を保持した。 |
| F2 | `e9f36424f03d11845b14eed56cc3bf17` → `a45b85130fc04113aa8b852ec95115f2` | 旧 GUID は main の `_BackupImport/.../Rooms/Parts/Floor2` で使用中。新規配置する ZIP 版へ一貫して参照を変更。 |
| W2 | `9f607d72d38f4ab41a718767e62b5586` → `647ee59ddcd14cbe9be950dd2c214bbf` | 旧 GUID は main の `_BackupImport/.../Rooms/Parts/Wall2` で使用中。新規配置する ZIP 版へ一貫して参照を変更。 |

| ZIP 設計ファイル | 適用した変換 |
| --- | --- |
| `Scenes/Shiraishi/ModelTest.unity` | なし |
| `DMDungeonGenerator/DemoData/Rooms/BigRoom.prefab` | F, W, D |
| `DMDungeonGenerator/DemoData/Rooms/Hallway.prefab` | F, W, D |
| `DMDungeonGenerator/DemoData/Rooms/Hallway 1.prefab` | F, W, D, F2 |
| `DMDungeonGenerator/DemoData/Rooms/Hallway 2.prefab` | F, W, D |
| `DMDungeonGenerator/DemoData/Rooms/Hallway 3.prefab` | F, W, D |
| `DMDungeonGenerator/DemoData/Rooms/Hallway 4.prefab` | F, W, D |
| `DMDungeonGenerator/DemoData/Rooms/Hallway 5.prefab` | F, W, D |
| `DMDungeonGenerator/DemoData/Rooms/Hallway 6.prefab` | F, W, D |
| `DMDungeonGenerator/DemoData/Rooms/LRoom.prefab` | F, W, D |
| `DMDungeonGenerator/DemoData/Rooms/LRoom 1.prefab` | F, W, D |
| `DMDungeonGenerator/DemoData/Rooms/LRoom 2.prefab` | F, W, D |
| `DMDungeonGenerator/DemoData/Rooms/LRoom 3.prefab` | F, W, D |
| `DMDungeonGenerator/DemoData/Rooms/LRoom 4.prefab` | F, W, D |
| `DMDungeonGenerator/DemoData/Rooms/LRoom 5.prefab` | F, W, D |
| `DMDungeonGenerator/DemoData/Rooms/LRoom 6.prefab` | F, W, D |
| `DMDungeonGenerator/DemoData/Rooms/LRoom 7.prefab` | F, W, D |
| `DMDungeonGenerator/DemoData/Rooms/HallwayStairs.prefab` | F, W, S, D |
| `DMDungeonGenerator/DemoData/Rooms/RoundRoom.prefab` | F, W, R, D |
| `DMDungeonGenerator/DemoData/Rooms/StairRoom.prefab` | F, W, S, D |
| `DMDungeonGenerator/DemoData/Rooms/ThroneRoom.prefab` | F, W, S, D |
| `DMDungeonGenerator/DemoData/Rooms/VoxelScale2/BigRoomVoxelScale2.prefab` | F, W, D |
| `DMDungeonGenerator/DemoData/Rooms/Parts/Doorway.prefab` | なし。`.meta` は main の `4c678…` を保持 |
| `DMDungeonGenerator/DemoData/Rooms/Parts/Floor2.prefab` | F。新規 `.meta` は下記 GUID |
| `DMDungeonGenerator/DemoData/Rooms/Parts/Wall2.prefab` | なし。新規 `.meta` は下記 GUID |
| `DMDungeonGenerator/DemoData/Rooms/Parts/Wall2_Set.prefab` | W2。新規 `.meta` は下記 GUID |
| `DMDungeonGenerator/DemoData/UsePrefabs/Parts/Doorway.prefab` | なし。`.meta` は main の `6f4…` を保持 |
| `DMDungeonGenerator/DemoData/UsePrefabs/Parts/Wall.prefab` | なし。`.meta` は main の `0f700…` を保持 |
| `DMDungeonGenerator/DemoData/UsePrefabs/StartRoom.prefab` | F, D |

`HallwayStairs` の同一パス `.meta` は main の `3eecc637ad6727b498d7bc13af7becff`、`Rooms/Parts/Doorway` は `4c678e873720dc740a8c6f02686d02bf`、`UsePrefabs/Parts/Doorway` は `6f4acab1e5ab978448fc85d88ed0b7a3`、`UsePrefabs/Parts/Wall` は `0f700cdfdabe0c14d86511c8aa0a65f3` を保持。旧 `HallwayStairs` GUID `bf761ad46935305488299e276fb01e49` は main の `Rooms/Stairs` に割当済みだが、今回の設計 YAML 内には参照がなかった。植物プレハブと植物材質でパスだけ移った 24 GUID は、参照先の本体が ZIP とバイト一致したため変換していない。

### ZIP に残っていた衝突マーカー

ZIP 原本と旧 `323c427` に Git の `<<<<<<< Updated upstream` / `=======` / `>>>>>>> Stashed changes` が残っていた。原本のままでは Unity YAML として無効なため、次の 15 ブロックで `Updated upstream` 側を採用した。`Stashed changes` 側には、別パスの `Stairs.prefab` や `PlankSet.prefab` の内容が `HallwayStairs` や `Rooms/Parts/Doorway` に混入していた箇所がある。選択した側の座標・階層・数値は変更していない。

| ファイル (`DMDungeonGenerator/DemoData/Rooms/` 以下) | 解消ブロック数 |
| --- | ---: |
| `BigRoom.prefab` | 2 |
| `Hallway 1.prefab` | 5 |
| `HallwayStairs.prefab` | 2 |
| `ThroneRoom.prefab` | 3 |
| `Parts/Doorway.prefab` | 3 |

## 新規採番と履歴回収

| 配置先 `.meta` | 旧 GUID → 新 GUID | 理由 |
| --- | --- | --- |
| `DMDungeonGenerator/DemoData/Rooms/Parts/Floor2.prefab.meta` | `e9f36424f03d11845b14eed56cc3bf17` → `a45b85130fc04113aa8b852ec95115f2` | `_BackupImport` の同名プレハブと衝突 |
| `DMDungeonGenerator/DemoData/Rooms/Parts/Wall2.prefab.meta` | `9f607d72d38f4ab41a718767e62b5586` → `647ee59ddcd14cbe9be950dd2c214bbf` | `_BackupImport` の同名プレハブと衝突 |
| `DMDungeonGenerator/DemoData/Rooms/Parts/Wall2_Set.prefab.meta` | `1c25ab9f8291bde4d8a62e3e7099e912` → `6c1d5ff78aea4991893d3a4a7728f2e9` | `_BackupImport` の同名プレハブと衝突。今回の対象内に旧 GUID への参照なし |
| `DMDungeonGenerator/DemoData/Nakada/OriginalRoom.meta` | `b88cbc306fa7e814a837fc4d3ad37ee0` → `95e059fd941c458e9d4d3223e45d625b` | 履歴のフォルダ GUID が main の `UsePrefabs/Resources/OriginalRooms.meta` と衝突 |

`bed1e3e` から `Nakada/OriginalRoom/TreasureBox.prefab` と `.meta` を元の GUID `7f7ddf9909e172e468dbcb9ae1452ac2` のまま回収。同じフォルダへ当時の `hokkaiBoxContainer.fbx`、`hokkaiBoxLid.fbx` とそれぞれの `.meta` も回収した。TreasureBox 内の FBX 参照は旧 GUID `4adcb5e019574694683023e536f8fd03` / `0eb90d11b3ad0e248b0c22f490eeacdb` のまま。履歴と main の同名 FBX は LFS ポインタの SHA-256 とサイズ、および importer 設定が一致するが、FBX 実体がないためメッシュの `fileID` 一致は実測できない。元の組を保持する方針を採った。

`Assets/Models/Materials/CeilingMaterial.mat` は main の `_MainTex` が `fileID: 2800000`、GUID `dc5d3fa85afaf3a46ad1e4e5a5bf24b3` (`ceilingTexture.png`) を参照することを確認。ZIP の `_MainTex: {fileID: 0}` では上書きしていない。

## コミット前の静的検証

1. `Assets` ツリーの `.meta` 886 件で GUID 重複 **0 件**。
2. 移植した YAML の GUID 参照は、以下の Unity 組み込み・パッケージ GUID を除き、`Assets` の `.meta` で未解決 **0 件**。除外した GUID は `0000000000000000d000000000000000`（組み込みアイコン）、`0000000000000000e000000000000000`（Unity default resources）、`0000000000000000f000000000000000`（unity_builtin_extra）、`1e3fdca004f2d45fe8abbed571a8abd5`（AI Navigation `NavMeshModifier`）、`31321ba15b8f8eb4c954353edc038b1d`（URP `Lit.mat`）、`474bcb49853aa07438625e644c072ee6`（URP `UniversalAdditionalLightData`）、`a79441f348de89743a2939f4d699eac1`（URP `UniversalAdditionalCameraData`）。両パッケージは `Packages/manifest.json` に記載がある。
3. ZIP 原本との比較では、参照変換のみで一致する設計 YAML は **24/29 件**。残り 5 件も、参照変換と上記の衝突マーカー解消を適用するとバイト一致する。つまり「ZIP 原本との差分は参照変換と `.meta` のみ」という厳密な条件は **5 件で不成立**。追加差分は 15 衝突ブロックの解消だけ。既存パスの `.meta` は main と同一、新規 `.meta` は上表の GUID 行以外 ZIP と同一。TreasureBox と旧 FBX の本体・`.meta` は `bed1e3e` と一致（フォルダ `.meta` の GUID 行を除く）。採用した YAML の配置・階層・数値は変えていない。

## 残る確認事項

- 移植 YAML のアセット GUID 未解決は 0 件。ただし、移植対象外の 21 プレハブが `UsePrefabs/Parts/Doorway` の main 版にあった個別 `fileID` を参照している。ZIP 版への置換後、その 21 `fileID` は YAML 内に存在しない。例: `DeadendDoor`、`CustomRoom`、`UsePrefabs/Resources/OriginalRooms` の複数プレハブ。対象外の YAML は変更しないというブリーフの制約に従い、参照は保留。Unity で Missing Prefab/override の有無を確認し、後続作業で対応を決める必要がある。
- 衝突解消した 5 プレハブは、`Updated upstream` 側の配置を Unity で原本デザインと照合。特に `BigRoom` と `Hallway 1` の座標・材質 override、および `ThroneRoom` と `HallwayStairs` の PrefabInstance を確認。
- Unity で `ModelTest` の宝物、植物、石材、Renderer のメッシュ・材質を確認。特に `TreasureBox` の見た目と旧 FBX のインポート後 `fileID` を確認。
- 各部屋、とくに `Hallway 1`、`HallwayStairs`、`RoundRoom`、`ThroneRoom` と `Wall2` / `Wall2_Set` の階層・座標・PrefabInstance・材質・NavMeshModifier を確認。`Floor` / `Wall` / `Stairs` / `RoundWall` が `_BackupImport` の原本相当を指すことを確認。
- `UsePrefabs/Parts/Doorway` と `Rooms/Parts/Doorway` の使い分け、`UsePrefabs/StartRoom`、既存 `TestDungeonSet*.asset` の階段参照、天井テクスチャと色を確認。
- LFS 実体を取得できる環境で FBX を再インポートし、Console の Missing Mesh / Missing Material / Missing Script を確認。

## 追記（2026-12-17 20:1x、Muse の検証で判明・修正）
- 初版の移植では UsePrefabs/Parts/Doorway.prefab の中身を ZIP 版に置き換えたため、main 側の利用者21ファイル（MediumRoom、SmallRoom、Stairs、DeadendDoor、NULLDoor 等）が main 版 Doorway の fileID を参照して壊れた（Unity 上で "Placeholder for referenced" 等として現れる）。
- 修正：UsePrefabs/Parts/Doorway.prefab は main の内容に復元した。ZIP の UsePrefabs 版 Doorway デザインは Doorway_ShiraishiDesign.prefab（新規 GUID）として別ファイルで保全した（どこからも参照されない、保全専用）。
- 設計側の部屋が参照する Doorway は Rooms/Parts/Doorway（GUID 4c678e87…）側で解決しており、この復元による設計側への影響はない。
- 既存の問題として残るもの：Door.prefab / Nakada/DeadendWall.prefab（と _BackupImport 内の複製）には、ZIP 版 Doorway の内部階層（fileID 6465344310535492571、4706469125419568703、8656542275597217397）を指す PrefabInstance 上書きがある。これらは main 時点でも解決できていなかった（PR #88 由来の既存破損）ため、今回の復旧範囲では扱っていない。必要なら階層ごとの統合を別途検討する。

## 追記2（2026-12-17 20:2x、MapCreate 側の破損の原因と修正）
- 症状：復旧ブランチで BigRoom MapCreate を開くと天井しか表示されず "Placeholder for referenced" が出る（main では正常）。
- 原因：移植した設計側の部屋が、部品（Floor / Wall / Doorway / Stairs / RoundWall / Floor2）を設計側コピー（Rooms/Parts 側）の GUID で参照していた。MapCreate 側の PrefabInstance 上書きは main 側部品（UsePrefabs/Parts）の GUID 経由で部屋内部のオブジェクトを辿るため、参照チェーンが切れて壁・床が解決できなくなっていた。fileID 自体は両版で共通だったため、fileID のみの照合では検出できなかった。
- 修正：移植ファイル29件について、部品参照 GUID を設計側→main 側へ付け替えた（Floor 88ba0b81→b1bfe8b4、Wall 5aaec589→0f700cdf、Doorway 4c678e87→6f4acab1、Stairs 1eed53db→4cb9e57a、RoundWall 77f422e6→235e996f、Floor2 a45b8513→e9f36424）。対応付けは CorrespondingSourceObject の fileID 一致から機械的に導出し、競合なし。
- 検証：BigRoom の m_SourcePrefab / CorrespondingSourceObject の GUID 構成が main と一致（Floor のインスタンス数が 15→16 なのは設計差分）。全ファイル再走査で GUID 重複 0、main 比の新規破損参照 0。
- 設計側の部品ファイル（Rooms/Parts の Doorway 等）自体は保全として残してあるが、部屋からは参照されなくなった。
