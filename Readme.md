# Mouse Utility

## Feature

| Key | Description |
| --- | ----------- |
| Hotkey -> Numpad1..9 | move mouse pointer (window 9-positions, Hotkey again to cancel) |
| Hotkey -> M | move active window |
| Hotkey -> R | resize active window |
| Hotkey -> F | fit active window to the largest free area |
| Hotkey -> T | pin / unpin active window as topmost |
| Hotkey -> B | send active window to the bottom of the Z-order |
| Hotkey -> I | minimize active window |
| Hotkey -> A | maximize / restore active window |
| Hotkey -> X | close active window |
| Hotkey -> S | snap active window to grid position |
| Hotkey -> E | extend an edge of active window (arrow key selects the edge) |
| Hotkey -> W | swap position and size of two windows |
| Hotkey -> K | stack multiple windows into the same position/size with a tab bar |
| Hotkey -> G | Window Set (show list / register multiple apps / launch & restore layout) |
| Hotkey -> . | increment mouse speed (1..20) |
| Hotkey -> , | decrement mouse speed (1..20) |
| Alt + Mouse Move | move mouse pointer at 2× speed |
| Ctrl + Mouse Move | move mouse pointer at 5× speed |

### システムトレイ

アプリ起動中は、タスクトレイに常駐アイコン（マウス形状）が表示されます。アイコンを右クリックすると以下のメニューが利用できます。

| メニュー | 説明 |
| :--- | :--- |
| **設定** | `config.toml` を Notepad で開きます。 |
| **再起動** | アプリを終了し、同じ実行ファイルを新しいプロセスとして起動し直します（設定ファイル変更の反映などに使用）。 |
| **停止** | アプリを終了します。 |

> [!TIP]
> トレイアイコンをダブルクリックすると、主なホットキーの使い方をポップアップで確認できます。表示されるキー名・速度倍率は `config.toml` の設定内容が反映されます。ポップアップはクリックするか約 5 秒で自動的に閉じます。

### move-mouse-pointer 

ホットキー（config.tomlのhotkeysに指定したキーのいずれか）を押した後、カーソル位置にあるウィンドウに対象が固定（カーソルがウィンドウ内にクリップ）され、その状態でテンキー（NumPad 1〜9）を押すことで、ウィンドウ内の 9 箇所の位置へマウスポインターを瞬時に移動させることができます。

- **ホットキー方式（モーダル入力）**:
  - ホットキー（config.tomlのhotkeysに指定したキーのいずれか）を押すと、**デスクトップ全体が黒色半透明の矩形で覆われ**、対象ウィンドウがその手前（最前面）に表示され、**カーソル周辺にポップアップヘルプ**が表示されます。
  - そのままテンキー待ち状態に入り、カーソルが対象ウィンドウ内に固定されます。
  - 続けて `NumPad 1〜9` を押すと該当位置へカーソルが移動し、待ち状態が終了します（ポップアップヘルプも閉じます）。
  - 待ち状態中にもう一度 ホットキー（あるいは `Esc` キー、マウスクリック）を押すと、移動を行わずにテンキー待ちをキャンセルします（ポップアップヘルプも閉じます）。
  - キー入力の処理が終わる（またはキャンセルする）と、黒色半透明の矩形およびポップアップヘルプは自動的に削除され、対象ウィンドウの最前面状態も元に戻ります。その後は次の ホットキー入力を待ちます。

#### テンキー配置と移動位置の対応

```
+---------------+---------------+---------------+
| 7: 左上       | 8: 上中央     | 9: 右上       |
+---------------+---------------+---------------+
| 4: 左中央     | 5: 中央       | 6: 右中央     |
+---------------+---------------+---------------+
| 1: 左下       | 2: 下中央     | 3: 右下       |
+---------------+---------------+---------------+
```

| キー | 移動位置 | 計算座標（ウィンドウ矩形内） | 説明 |
| :--- | :--- | :--- | :--- |
| **Hotkey -> NumPad 7** | 左上 (Top-Left) | `(Left + 10, Top + 10)` | ウィンドウの左上隅（タイトルバー左側付近）へ移動 |
| **Hotkey -> NumPad 8** | 上中央 (Top-Center) | `(CenterX, Top + 10)` | ウィンドウの上辺中央（タイトルバー中央付近）へ移動 |
| **Hotkey -> NumPad 9** | 右上 (Top-Right) | `(Right - 10, Top + 10)` | ウィンドウの右上隅（閉じるボタン付近）へ移動 |
| **Hotkey -> NumPad 4** | 左中央 (Middle-Left) | `(Left + 10, CenterY)` | ウィンドウの左辺中央へ移動 |
| **Hotkey -> NumPad 5** | 中央 (Center) | `(CenterX, CenterY)` | ウィンドウの真ん中へ移動 |
| **Hotkey -> NumPad 6** | 右中央 (Middle-Right) | `(Right - 10, CenterY)` | ウィンドウの右辺中央へ移動 |
| **Hotkey -> NumPad 1** | 左下 (Bottom-Left) | `(Left + 10, Bottom - 10)` | ウィンドウの左下隅へ移動 |
| **Hotkey -> NumPad 2** | 下中央 (Bottom-Center) | `(CenterX, Bottom - 10)` | ウィンドウの下辺中央へ移動 |
| **Hotkey -> NumPad 3** | 右下 (Bottom-Right) | `(Right - 10, Bottom - 10)` | ウィンドウの右下隅へ移動 |

> [!NOTE]
> - **黒色半透明オーバーレイ**: ホットキーを押すと、全モニタ（仮想スクリーン）を覆う黒色半透明ウィンドウが表示され、対象ウィンドウだけがその手前に浮き上がって見えます。オーバーレイはクリックを透過するため、対象ウィンドウの操作を妨げません。
> - **カーソルクリップ機能**: ホットキーを押してテンキー待ち状態に入っている間はマウスカーソルの移動可能範囲が対象ウィンドウ内に制限（`ClipCursor`）されます。移動完了時、またはもう一度 ホットキー（もしくは `Esc` キー）を押すと自動的に制限が解除されます。
> - **マージン**: 各隅の座標はウィンドウ境界の外に出てしまわないよう、境界から内側へ 10px のオフセットが自動適用されます。


### マウス移動速度変更

```
Hotkey -> '.'
  マウス移動速度を 1 増加する（1..20）
Hotkey -> ','
  マウス移動速度を 1 減少する（1..20）
```

`Alt` または `Ctrl` キーを押しながらマウスを動かすと、設定された倍率に応じてマウスポインターが高速化または低速化（減速）します。

| キー | 倍率 | 説明 |
| :--- | :---: | :--- |
| **Alt** + マウス移動 | **2倍**（既定） | 通常の移動量を 2 倍に増幅（`0.5` を指定すると移動速度を半分に低下） |
| **Ctrl** + マウス移動 | **5倍**（既定） | 通常の移動量を 5 倍に増幅 |
| **Ctrl + Alt** + マウス移動 | **5倍** | Ctrl が優先される |

> [!NOTE]
> - 移動速度の倍率は小数を指定可能（例: `0.5` で半減、`2` で 2 倍）です。config.toml で変更可能。
> - 高速移動中に画面端を超えようとした場合は、仮想スクリーンの端にクランプされます。
> - キーを離すと即座に通常速度に戻ります。


### Window Move 動作フロー

```
Hotkey -> M 押下
  ↓ 対象ウィンドウ取得・デスクトップ/タスクバー除外チェック
  ↓ ウィンドウ移動モード開始（マウス移動に伴い対象ウィンドウがリアルタイム追従）
[移動決定]
  マウスクリック（左クリック）、または Enter キー押下 → 現在位置で移動を決定・モード終了
[移動キャンセル]
  他の入力（Esc、その他のキー、右クリック等） → 移動前の位置に戻してモード終了
```

- ホットキーを押して対象ウィンドウを選択後、`M` キーを押すことでウィンドウ移動モードに入ります。
- 移動モード中は、マウスの移動に伴い対象ウィンドウもリアルタイムに移動します。
- **カーソル形状**: 移動モード中はマウスカーソルが**手のひら（開いた手）形状**に変化し、移動操作中であることが視覚的に分かります。モード終了時（決定・キャンセル）には標準の矢印カーソルへ戻ります。
- **移動の決定**: マウスクリック（左クリック）または `Enter` キーを押すと、現在の位置で移動を確定して移動モードを終了します。
- **移動のキャンセル**: それ以外の入力（`Esc` やその他のキー、右クリックなど）があった場合は、ウィンドウを移動前の位置に戻して移動モードを終了します。


### Window Resize 動作フロー

```
Hotkey -> R 押下
  ↓ 対象ウィンドウ取得・デスクトップ/タスクバー除外チェック
  ↓ 半透明青色オーバーレイ表示
  ↓ マウス→BOX左上へ移動
[TopLeft フェーズ]
  マウス移動 → オーバーレイをリアルタイム再描画
  左クリック → 左上座標確定・マウス→BOX右下へ移動
[BottomRight フェーズ]
  マウス移動 → オーバーレイをリアルタイム再描画
  左クリック → 右下座標確定・MoveWindow() でウィンドウリサイズ
[終了条件]
  左クリック以外のマウスイベント → モード即時終了・オーバーレイ消去
```


### Window Fit 動作フロー

```
Hotkey -> F 押下
  ↓ 対象ウィンドウ取得（カーソル直下のウィンドウ）
  ↓ 対象ウィンドウが存在するモニタの作業領域を取得
  ↓ outer_spacing を適用した利用可能領域を算出
  ↓ 他の可視ウィンドウを inner_spacing 分拡張して障害物として収集
  ↓ 座標圧縮により、面積が最大になる空き矩形を探索
  ↓ MoveWindow() で対象ウィンドウを移動・リサイズ
```

- 対象ウィンドウは、現在のモニタの作業領域（タスクバーを除く）内で**面積が最大になる空き矩形**へ移動します。
- `outer_spacing` によりデスクトップ端との余白を、`inner_spacing` により他のウィンドウとの余白を確保します。
- 他のウィンドウは `inner_spacing` 分だけ外側に拡張した領域として扱われるため、移動後のウィンドウとの間に必ず `inner_spacing` 以上の間隔が空きます。


### Window Topmost 固定 / 解除 動作フロー

```
Hotkey -> T 押下
  ↓ カーソル直下の対象ウィンドウ取得
  ↓ 現在の最前面（TopMost）状態を判定
  ↓ 状態を反転（HWND_TOPMOST ⇔ HWND_NOTOPMOST）
  ↓ カーソル周辺にトースト通知を表示
```

- ホットキーを押して対象ウィンドウを選択後、`T` キーを押すことで、そのウィンドウの「最前面表示（TopMost）」の固定と解除をトグル切り替えできます。
- 固定されたウィンドウは、他のウィンドウを操作しても背面に隠れず最前面に表示され続けます。
- 再度 `Hotkey -> T` を押すと固定が解除され、通常のウィンドウ表示に戻ります。
- 切り替え時には、カーソル周辺に「最前面に固定しました (TopMost: ON)」または「最前面固定を解除しました (TopMost: OFF)」のポップアップ通知が約 1.5 秒間表示されます。


### Window 最背面（Z-order 最下位）移動 動作フロー

```
Hotkey -> B 押下
  ↓ カーソル直下の対象ウィンドウ取得
  ↓ 最前面（TopMost）属性があれば解除 (HWND_NOTOPMOST)
  ↓ SetWindowPos(HWND_BOTTOM) で Z-order の最背面へ移動
  ↓ カーソル周辺にトースト通知を表示
```

- ホットキーを押して対象ウィンドウを選択後、`B` キーを押すことで、そのウィンドウの Z-order を最下位（最背面）へ移動させます。
- 作業中のウィンドウを最小化することなく、他の重なっているウィンドウの背後へ素早く退避させたい場合に便利です。
- 対象ウィンドウが最前面（TopMost）に固定されていた場合は、最前面固定が解除された上で最背面に移動します。
- 実行時には、カーソル周辺に「最背面に移動しました (Send to Bottom)」のポップアップ通知が約 1.5 秒間表示されます。


### Window 最小化 / 最大化 / 閉じる

ホットキーを押して対象ウィンドウを選択後、以下のキーでウィンドウ操作を行えます。

| キー | 動作 | 説明 |
| :--- | :--- | :--- |
| **Hotkey -> I** | 最小化 | 対象ウィンドウを最小化します（タスクバーへ格納）。 |
| **Hotkey -> A** | 最大化 / 元に戻す | 対象ウィンドウを最大化します（すでに最大化されている場合は元の通常サイズに戻します）。 |
| **Hotkey -> X** | ウィンドウを閉じる | 対象ウィンドウへ `WM_CLOSE` を送信して閉じます（未保存ファイルがある場合は通常の保存確認が出ます）。 |

各操作の実行時には、カーソル周辺にポップアップ通知が表示されます。


### Window Snap 動作フロー

```
Hotkey -> S 押下
  ↓ 対象ウィンドウ取得・デスクトップ/タスクバー除外チェック
  ↓ スナップ選択 UI（1x1〜4x4 グリッド一覧）を表示
[選択]
  グリッドにマウスをホバー → アクセントカラーでハイライト
  左クリック → 選択したグリッドサイズに合わせてウィンドウを移動・リサイズ
[キャンセル]
  Rect 外クリック、または任意のキー入力 → キャンセルして UI を閉じる
```

- `outer_spacing` と `inner_spacing` を考慮した配置位置で `MoveWindow()` を実行します。
- 最大化されていた場合は復元してからスナップします。


### Window 辺拡張 動作フロー

```
Pause -> E 押下
  ↓ 対象ウィンドウ取得・デスクトップ/タスクバー除外チェック
[辺の選択]
  矢印キー（← → ↑ ↓）または WASD キーで対象の辺を選択
  ↓ カーソルを対象の辺の中央へ移動し、形状を <-> （左右）/ 上下矢印 に変更
[辺の移動]
  マウス移動 → 対象の辺がマウスに追従して移動（最小サイズ 50px）
  選択時と同じ矢印キーをもう一度押下 → Desktop の境界まで辺を拡張して終了
  その他のキー入力・マウスクリック・ホイール操作 → その時点の位置で終了
```

- 「Desktop の境界」は対象ウィンドウがあるモニタの作業領域（タスクバーを除く）で、`outer_spacing` を考慮した位置まで拡張します。
- 辺選択待ちで矢印キー以外のキー（Esc を含む）を押すとキャンセルします。
- 最大化されていた場合は復元してから辺を移動します。
- キーリピートは無視されるため、矢印キーを押しっぱなしにしても拡張は実行されません。


### Window Swap（位置・サイズ入れ替え）動作フロー

```
Hotkey -> W 押下
  ↓ 1つ目の対象ウィンドウ取得（Pause 押下時のカーソル直下のウィンドウ）
  ↓ デスクトップ背景・タスクバー・最大化ウィンドウ除外チェック
  ↓ 1つ目のウィンドウを半透明のアクセント色で塗りつぶし
  ↓ 「入れ替えるWindowをクリックしてください」を表示（カーソルを人差し指形状へ変更）
[2つ目のウィンドウ選択]
  入れ替え先のウィンドウを左クリック
  ↓ デスクトップ背景・タスクバー・最大化ウィンドウ除外チェック
  ↓ 2つのウィンドウの位置とサイズを入れ替え
[キャンセル]
  右クリック・中クリック・ホイール、または修飾キー以外のキー入力（Esc 等） → キャンセル
```

- 2つのウィンドウの位置とサイズ（幅・高さ）を相互に入れ替えます。
- 選択待ち中は、1つ目のウィンドウが半透明のアクセント色で強調表示され、マウスポインタが人差し指形状になります。
- デスクトップ背景ウィンドウ、タスクバー、および最大化状態のウィンドウは操作対象外です（1つ目・2つ目のいずれであっても入れ替えは実行されません）。
- 2つ目のウィンドウ選択中も `Alt` / `Ctrl` + マウス移動による速度変更が利用できます。


### Window Stack（複数ウィンドウの重ね合わせ・タブ切り替え）動作フロー

```
Hotkey -> K 押下
  ↓ 基準ウィンドウ取得（カーソル直下のウィンドウ）
  ↓ 基準ウィンドウを半透明のアクセント色で塗りつぶし
  ↓ 「click window to select, press Enter to stack them」を表示（カーソルを人差し指形状へ変更）
[ウィンドウ選択（複数可）]
  重ねたいウィンドウを左クリック → 半透明アクセント色で強調表示（再クリックで選択解除）
  ※ 必要な回数だけ繰り返し選択可能
[確定]
  Enter キー押下
  ↓ 半透明アクセント色とポップアップを消去
  ↓ 上辺のタブバー高さ（28px）分だけ基準・選択ウィンドウの上端を下げて高さを調整し、同じ位置・サイズに重ねる
  ↓ 基準ウィンドウを最前面（アクティブ）に切り替え
  ↓ スタック領域の上辺に最上位（TopMost）のタブ切り替えバーを表示
[中断]
  Enter 以外のキー入力（修飾キーを除く）、または左クリック以外のマウス操作 → 中断して待機状態へ戻る
```

- **タブ切り替えバー**:
  - スタックされた各ウィンドウのタイトルがタブとして表示され、クリックすると背面に隠れたウィンドウを前面（アクティブ）に切り替えられます（最小化されていた場合は復元して前面化）。
  - タブバー上でマウスホイールを上下に回転すると、表示するスタックウィンドウを順次切り替えられます（上回転で左／前のタブ、下回転で右／次のタブ。左端・右端に達すると反対端へ wrap-around します）。
  - スタック未管理のアプリウィンドウのタイトルバーをドラッグしてタブバー上へドロップすると、そのウィンドウをスタックに追加し、アクティブタブとして前面に表示します（ドラッグ中にタブバー上へ重ねるとハイライト表示されます）。
  - タブバー内のタブボタンをタブバー外へドラッグ＆ドロップすると、そのウィンドウをスタック管理下から除外します（残りが 2 つ未満になった場合はタブバーが自動で閉じます）。
  - アクティブなウィンドウのタブは Windows アクセントカラーで強調表示されます。右端の `×` ボタンでタブバーを閉じられます（スタック内のウィンドウが 2 つ未満になった場合も自動で閉じます）。
- **移動・サイズ変更の追従**:
  - スタック中のいずれかのウィンドウを移動またはリサイズすると、タブバーと背面に隠れた他のスタックウィンドウも同じ位置・サイズに自動で追従します。
- **仮想デスクトップ切り替え対応**:
  - Windows の仮想デスクトップを切り替えてスタックウィンドウが現在のデスクトップに無くなると、タブバーは自動的に非表示になり、元のデスクトップに戻ると再表示されます。
- デスクトップ背景、タスクバー、最小化中のウィンドウ、および本アプリ自身のウィンドウは選択対象外です。


### Window Set（複数アプリ一括起動・配置復元）動作フロー

```
Hotkey -> G 押下
  ↓ 登録済みの呼び出しキーとアプリ名一覧をポップアップ表示
[登録モード（Hotkey -> G -> G）]
  もう一度 G キーを押下（または一覧の「新規登録モードを開始」をクリック）
  ↓ 複数の対象ウィンドウを順に左クリック（選択したウィンドウは半透明のアクセント色で塗りつぶし、再クリックで解除）
  ↓ G / Esc 以外のキー（呼び出しキー）を押下
  ↓ 各ウィンドウのアプリパス・working-dir・コマンドライン引数（Params）・位置・サイズを config.toml に保存して終了
[起動・復元（Hotkey -> G -> 呼び出しキー）]
  登録済みの呼び出しキーを押下（または一覧の該当行をクリック）
  ↓ 紐付けられた複数アプリを新規起動し、記録したウィンドウ位置とサイズを復元
[削除（Hotkey -> G -> Delete / BackSpace、または一覧の [×]）]
  一覧表示中に Delete / BackSpace キーを押下（または「削除モードを開始」をクリック）
  ↓ 削除する呼び出しキーを押下（または一覧の該当行をクリック） → config.toml から削除
  ※ 一覧表示中の各行右端にある [×] をクリックして直接削除することも可能
[キャンセル]
  一覧表示中・削除モード中: Esc、一覧外クリック
  登録モード中: Esc、右クリック
```

- 登録キーは `[hotkey] window_set_key`（既定 `"G"`）で変更できます（最前面固定の `"T"` と競合しないよう既定値を `"G"` としています）。
- 登録された Window Set は `config.toml` に `[[window_set.<呼び出しキー>]]` 形式で自動追記され、アプリを再起動せずにそのまま呼び出せます。
- 登録モード中も `Alt` / `Ctrl` + マウス移動による速度変更が利用できます。


## 設定ファイル

`%LOCALAPPDATA%\cs-mouse-ctrl\config.toml` で動作をカスタマイズできます。
ファイルが存在しない場合、アプリ起動時にデフォルト値で**自動生成**されます。

```toml
# cs-mouse-ctrl 設定ファイル
# 変更後はアプリを再起動してください。

[speed_multiplier]
# Alt キーを押しながらマウス移動したときの速度倍率（数値。0.5で半分に低下、2で2倍など）
alt = 2
# Ctrl キーを押しながらマウス移動したときの速度倍率（数値。0.5で半分に低下、5で5倍など）
ctrl = 5

[hotkey]
# NumPad 待ち受けを起動するキー名の配列（Windows Forms の Keys 列挙体の名前）
# 例: ["Pause", "Break"], ["F12"], ["ScrollLock"]
# "Break" は Ctrl+Break に対応します。
hotkeys = ["Pause", "Break"]

# ウィンドウ移動モードを起動するトリガーキー名（Windows Forms の Keys 列挙体の名前）
# 例: "M"
move_key = "M"

# ウィンドウリサイズモードを起動するトリガーキー名（Windows Forms の Keys 列挙体の名前）
# 例: "R", "F10", "F9"
resize_key = "R"

# ウィンドウを空きエリアへフィットさせるキー名（Windows Forms の Keys 列挙体の名前）
# 例: "F", "F8"
fit_key = "F"

# ウィンドウの最前面（Topmost）固定/解除をトグルするキー名（Windows Forms の Keys 列挙体の名前）
# 例: "T"
topmost_key = "T"

# ウィンドウの Z-order を最背面（最下位）へ移動するキー名（Windows Forms の Keys 列挙体の名前）
# 例: "B"
bottom_key = "B"

# 対象ウィンドウを最小化するキー名（Windows Forms の Keys 列挙体の名前）
# 例: "I"
minimize_key = "I"

# 対象ウィンドウを最大化するキー名（Windows Forms の Keys 列挙体の名前）
# 例: "A"
maximize_key = "A"

# 対象ウィンドウを閉じるキー名（Windows Forms の Keys 列挙体の名前）
# 例: "X"
close_key = "X"

# 辺拡張モードを起動するトリガーキー名（Windows Forms の Keys 列挙体の名前）
# 例: "E"
edge_key = "E"

# 2つのウィンドウの位置とサイズを入れ替えるトリガーキー名（Windows Forms の Keys 列挙体の名前）
# 例: "W"
swap_key = "W"

# Window Stack モードを起動するトリガーキー名（Windows Forms の Keys 列挙体の名前）
# 例: "K"
stack_key = "K"

# Window Set 機能を呼び出すトリガーキー名（Windows Forms の Keys 列挙体の名前）
# 例: "G", "L"
window_set_key = "G"

[window_fit]
# デスクトップ端との余白（上, 右, 下, 左 の順、px）
outer_spacing = [10, 10, 10, 10]
# ウィンドウ間の余白（px）
inner_spacing = 10

[window_stack]
# タブバーの高さ（px、最小 16）
tab_bar_height = 28
# 選択中タブの色（"#RRGGBB" 形式、または "accent" で Windows アクセントカラー）
selected_color = "accent"
# 背景色（"#RRGGBB" 形式）
background_color = "#2D2D2D"
# ホバー色（"#RRGGBB" 形式）
hover_color = "#444444"
# 透過率 / 不透明度（0.1〜1.0、1.0 で不透明、値が小さいほど透過）
opacity = 1.0
# ボタンのマージン（px）
button_margin_top = 0
button_margin_bottom = 0
button_margin_left = 0
button_margin_right = 0
# ボタンの角を丸めるか（true / false）
button_rounded = false
# ボタンの角丸半径（px、button_rounded = true のときに有効）
button_corner_radius = 6
# タブバー外周枠を描画するか（true / false）
tab_bar_border = true
# タブバーウィンドウの背景色（"#RRGGBBAA" 形式、AA=00 で完全透過・FF で不透明）
tab_bar_bg_rgba = "#1E1E1EFF"

[popup]
# Pause キー押下時のポップアップ表示トランジション
# 選択肢: "none", "fade", "slide_up", "slide_down", "slide_left", "slide_right", "zoom", "wipe_down", "wipe_up"
transition = "fade"
# トランジションの再生時間（ms、50〜1000）
transition_duration_ms = 150

# Window Set 登録データ（登録モードから自動追記されます）
# [[window_set.1]]
# app_path = "C:\\Windows\\System32\\notepad.exe"
# working_dir = "C:\\Users\\user"
# Params = [ "param1", "param2" ]
# x = 100
# y = 100
# width = 800
# height = 600
```

### 設定項目一覧

| セクション | キー | 型 | 既定値 | 説明 |
| :--- | :--- | :--- | :--- | :--- |
| `[speed_multiplier]` | `alt` | 数値 | `2` | Alt + マウス移動の速度倍率（0.5 等の小数指定で減速可能） |
| `[speed_multiplier]` | `ctrl` | 数値 | `5` | Ctrl + マウス移動の速度倍率（0.5 等の小数指定で減速可能） |
| `[hotkey]` | `hotkeys` | 文字列配列 | `["Pause", "Break"]` | NumPad 待ち受けを起動するキー名の配列 |
| `[hotkey]` | `move_key` | 文字列 | `"M"` | ウィンドウ移動モードのトリガーキー |
| `[hotkey]` | `resize_key` | 文字列 | `"R"` | ウィンドウリサイズモードのトリガーキー |
| `[hotkey]` | `fit_key` | 文字列 | `"F"` | ウィンドウを空きエリアへフィットさせるキー |
| `[hotkey]` | `topmost_key` | 文字列 | `"T"` | ウィンドウの最前面（Topmost）固定/解除をトグルするキー |
| `[hotkey]` | `bottom_key` | 文字列 | `"B"` | ウィンドウの Z-order を最背面（最下位）へ移動するキー |
| `[hotkey]` | `minimize_key` | 文字列 | `"I"` | 対象ウィンドウを最小化するキー |
| `[hotkey]` | `maximize_key` | 文字列 | `"A"` | 対象ウィンドウを最大化するキー |
| `[hotkey]` | `close_key` | 文字列 | `"X"` | 対象ウィンドウを閉じるキー |
| `[hotkey]` | `snap_key` | 文字列 | `"S"` | ウィンドウスナップ選択 UI を起動するキー |
| `[hotkey]` | `tile_key` | 文字列 | `"L"` | タイルレイアウト選択 UI を起動するキー（Pause → L） |
| `[window_tile]` | `min_window_height` | 整数 | `300` | タイル対象とするウィンドウの最小高さ（px）。この値以下は対象外 |
| `[hotkey]` | `edge_key` | 文字列 | `"E"` | 辺拡張モードを起動するキー |
| `[hotkey]` | `swap_key` | 文字列 | `"W"` | 2つのウィンドウの位置とサイズを入れ替えるキー |
| `[hotkey]` | `stack_key` | 文字列 | `"K"` | Window Stack モードを起動するキー |
| `[hotkey]` | `window_set_key` | 文字列 | `"G"` | Window Set 機能（一覧表示 / 登録 / 起動）を呼び出すキー |
| `[window_fit]` | `outer_spacing` | 整数配列 | `[10, 10, 10, 10]` | デスクトップ端との余白（上, 右, 下, 左） |
| `[window_fit]` | `inner_spacing` | 整数 | `10` | ウィンドウ間の余白 |
| `[window_stack]` | `tab_bar_height` | 整数 | `28` | Window Stack タブバーの高さ（px、最小 16） |
| `[window_stack]` | `selected_color` | 文字列 | `"accent"` | 選択中タブの背景色（`"#RRGGBB"` 形式、または `"accent"` で Windows アクセントカラー） |
| `[window_stack]` | `background_color` | 文字列 | `"#2D2D2D"` | 非選択タブ・タブバーの背景色（`"#RRGGBB"` 形式） |
| `[window_stack]` | `hover_color` | 文字列 | `"#444444"` | ホバー中タブの背景色（`"#RRGGBB"` 形式） |
| `[window_stack]` | `opacity` | 小数 | `1.0` | タブバーの不透明度（`0.1`〜`1.0`、値が小さいほど透過） |
| `[window_stack]` | `button_margin_top` | 整数 | `0` | タブボタンの上マージン（px） |
| `[window_stack]` | `button_margin_bottom` | 整数 | `0` | タブボタンの下マージン（px） |
| `[window_stack]` | `button_margin_left` | 整数 | `0` | タブボタンの左マージン（px） |
| `[window_stack]` | `button_margin_right` | 整数 | `0` | タブボタンの右マージン（px） |
| `[window_stack]` | `button_rounded` | 真偽値 | `false` | タブボタンの角を丸めるか（`true` / `false`） |
| `[window_stack]` | `button_corner_radius` | 整数 | `6` | タブボタンの角丸半径（px、`button_rounded = true` のときに有効） |
| `[window_stack]` | `tab_bar_border` | 真偽値 | `true` | タブバーウィンドウの外周枠を描画するか（`true` / `false`） |
| `[window_stack]` | `tab_bar_bg_rgba` | 文字列 | `"#1E1E1EFF"` | タブバーウィンドウの背景色（`"#RRGGBBAA"` 形式、`AA=00` で完全透過・`FF` で不透明） |
| `[popup]` | `transition` | 文字列 | `"fade"` | Pause キー押下時のポップアップ表示トランジション（`"none"`, `"fade"`, `"slide_up"`, `"slide_down"`, `"slide_left"`, `"slide_right"`, `"zoom"`, `"wipe_down"`, `"wipe_up"`） |
| `[popup]` | `transition_duration_ms` | 整数 | `150` | ポップアップ表示トランジションの再生時間（ms、`50`〜`1000`） |

> [!NOTE]
> 各ホットキー設定には [Windows Forms の `Keys` 列挙体](https://learn.microsoft.com/ja-jp/dotnet/api/system.windows.forms.keys)の名前を指定します（例: `"Pause"`, `"R"`, `"F12"`, `"ScrollLock"`, `"F"`, `"T"`, `"B"`, `"I"`, `"A"`, `"X"`）。
>
> `hotkeys` は配列で指定し、複数のキーを登録できます。`"Break"` は `Ctrl+Break` に対応します（内部的には `Keys.Cancel`）。旧形式の `pause_key = "Pause"` も後方互換のため引き続き読み込まれます。
>
> `outer_spacing` は `[上, 右, 下, 左]` の順に 4 つの整数を指定します（例: `outer_spacing = [40, 10, 10, 10]`）。


## Release ビルド & 実行方法

### ビルド

```powershell
cd h:\prj\cs-mouse-ctrl
dotnet build -c Release
```

または、単体の `.exe` として配布したい場合（依存なし・単一ファイル）:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

### 出力先

| コマンド | 出力先 |
|---|---|
| `dotnet build -c Release` | `bin\Release\net9.0-windows\cs-mouse-ctrl.exe` |
| `dotnet publish ...` | `bin\Release\net9.0-windows\win-x64\publish\cs-mouse-ctrl.exe` |

### 実行

```powershell
# build した場合
h:\prj\cs-mouse-ctrl\bin\Release\net9.0-windows\cs-mouse-ctrl.exe

# publish した場合
h:\prj\cs-mouse-ctrl\bin\Release\net9.0-windows\win-x64\publish\cs-mouse-ctrl.exe
```

> [!TIP]
> このツールはキーボード・マウスの低レベルフックを使うため、**管理者権限なしでも動作**しますが、UAC が有効な環境で他の管理者権限プロセスのウィンドウをリサイズしたい場合は管理者として実行してください。

> [!NOTE]
> バックグラウンドで常駐するツールです。タスクトレイのアイコンを右クリックして **停止** を選ぶと終了できます。また、新しいインスタンスを起動すると既存インスタンスが自動終了します（後優先の仕様）。

## TODO

### Hotkey -> ? to display the window process information

### Hotkey -> Tab to switch the target window

### Window Tile（Pause → L）

アクティブな仮想デスクトップ上の、UI を表示したモニタにあるウィンドウをレイアウトに沿って一括配置します。
最小化・最上位固定・高さが `min_window_height` 以下のウィンドウは対象外です。
レイアウトはクリックまたはキー `1`〜`9`, `0`, `A`, `B` で選択します（`L` で自動レイアウト選択、Esc でキャンセル）。
`Pause → L → L` でウィンドウ数に応じたレイアウトを自動選択し、連続して実行すると候補内の別レイアウトへ順に切り替えます。

1. 上下2分割　2. 左右2分割　3. 縦3分割（3列）　4. 横3分割（3行）　5. 左半分＋右上下　6. 右半分＋左上下　7. 4分割　8. 縦3・左上下（4分割）　9. 縦3・中上下（4分割）　0. 縦3・右上下（4分割）　A. 上2・下3（5分割）　B. 上3・下2（5分割）

対象ウィンドウ数がレイアウトの枠数より多い場合、余ったウィンドウは各枠へ順に Window Stack として重ねます。
