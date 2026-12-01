# METAL REBELS

Game hành động 2D side-scrolling Run-and-Gun kết hợp Action Platformer, phát triển bằng Unity (URP 2D). Người chơi điều khiển đặc nhiệm **Marco** đột nhập đảo Raven, chiến đấu với lực lượng Black Viper, giải cứu con tin và phá hủy siêu vũ khí **PROJECT TITAN** qua 3 màn chơi.

## Mục lục

- [Thông tin project](#thông-tin-project)
- [Cài đặt và chạy project](#cài-đặt-và-chạy-project)
- [Hướng dẫn điều khiển](#hướng-dẫn-điều-khiển)
- [Tổng quan gameplay & hệ thống đã triển khai](#tổng-quan-gameplay--hệ-thống-đã-triển-khai)
- [Cấu trúc thư mục](#cấu-trúc-thư-mục)
- [Kiến trúc giao tiếp giữa các module](#kiến-trúc-giao-tiếp-giữa-các-module)
- [Phân công thành viên](#phân-công-thành-viên)
- [Quy ước Git & Unity](#quy-ước-git--unity)
- [Tài liệu liên quan](#tài-liệu-liên-quan)

---

## Thông tin project

| Thuộc tính | Giá trị |
|---|---|
| Tên game | **Metal Rebels** |
| Nhóm thực hiện | **Apex Group - Nhóm 8** (Khoa CNTT — Đại học Thủy Lợi) |
| Thể loại | 2D Side-scrolling Run-and-Gun / Action Platformer |
| Engine | Unity **6000.6.4f1** |
| Render Pipeline | Universal Render Pipeline (URP 2D) |
| Hệ thống Input | Unity Input System (`Assets/Settings/InputSystem_Actions.inputactions`) |
| Repository | `https://github.com/Viethoang2005/Metal-Rebels.git` (nhánh chính: `main`) |

### Danh sách Scene trong Build Settings

1. `Assets/_Project/Game/Scenes/MainMenu.unity` *(Scene khởi chạy)*
2. `Assets/_Project/Game/Scenes/Level_01.unity` — **Màn 1: Đột nhập căn cứ Raven** (Boss: **Viper**)
3. `Assets/_Project/Game/Scenes/Level_02.unity` — **Màn 2: Vượt rừng sâu** (Boss: **Cabrakan**)
4. `Assets/_Project/Game/Scenes/Level_03.unity` — **Màn 3: Tổng tấn công** (Boss: **PROJECT TITAN**)

---

## Cài đặt và chạy project

### Yêu cầu môi trường

- Unity Hub & Unity Editor **6000.6.4f1**
- Git và **Git LFS** (`.gitattributes` cấu hình LFS cho asset ảnh, âm thanh và file nhị phân)

### Clone và mở bằng Unity

```powershell
git lfs install
git clone https://github.com/Viethoang2005/Metal-Rebels.git
cd Metal-Rebels
git lfs pull
```

1. Mở **Unity Hub** → **Add** → **Add project from disk** → chọn thư mục `MetalRebels`.
2. Mở project bằng phiên bản Unity **6000.6.4f1** và chờ Unity import tài nguyên, khôi phục package theo `Packages/manifest.json`.
3. Để chơi trọn vẹn luồng Main Menu, âm thanh (`AudioManager`) và lưu tiến trình, mở scene `Assets/_Project/Game/Scenes/MainMenu.unity` và nhấn **Play**.

---

## Hướng dẫn điều khiển

Xử lý tập trung tại `PlayerInputHandler.cs` (hỗ trợ bàn phím, chuột và gamepad):

| Phím / Thao tác | Chức năng |
|---|---|
| `A` / `D` hoặc `Mũi tên Trái` / `Phải` | Di chuyển sang trái / phải |
| `W` hoặc `Mũi tên Lên` | Ngắm bắn thẳng lên trên |
| `S` hoặc `Mũi tên Xuống` | Ngắm bắn xuống dưới (khi đang trên không) |
| `C` | Ngồi né đạn (hạ thấp hitbox) và bắn thấp |
| `Space` | Nhảy (hỗ trợ coyote time & jump buffer) |
| `J` / `Enter` / `Chuột trái` | Bắn súng (nhấp hoặc giữ phím) |
| `G` | Ném lựu đạn (nổ sau 3 giây, bán kính 3m) |
| `R` | Nạp đạn cho vũ khí hiện tại |
| `E` | Giải cứu con tin |
| `1` / `2` / `3` / `4` | Chọn nhanh vũ khí (`Pistol`, `Shotgun`, `Assault Rifle`, `Rocket Launcher`) |
| `Q` / `Tab` / `Con lăn chuột` | Chuyển đổi vũ khí trước / sau |
| `ESC` | Tạm dừng / mở menu Pause trong màn chơi |

---

## Tổng quan gameplay & hệ thống đã triển khai

### 1. Nhân vật Marco (`Module_Player`)
- **Sinh tồn:** `100 HP` mỗi mạng, tổng `3 mạng`. Khi mất 1 mạng sẽ hồi sinh tại checkpoint gần nhất với đầy `100 HP` và `2 giây` bất tử; sau khi nhận sát thương có `1 giây` bất tử nhấp nháy.
- **Vũ khí & trang bị** (`Assets/_Project/Core/Data/Weapon_*.asset` & `PlayerCombat.cs`):

| Vũ khí / Trang bị | Sát thương | Nhịp bắn | Băng đạn | Đạn dự trữ tối đa | Nạp đạn | Ghi chú |
|---|---:|---:|---:|---:|---:|---|
| **Pistol** | 20 | 2 phát/s | Vô hạn | Vô hạn | Không | Vũ khí mặc định |
| **Shotgun** | 50 | 1 phát/s | 8 | 30 | 3 giây | Nổ tầm gần bán kính 1.5m |
| **Assault Rifle** | 15 | 5 phát/s | 30 | 120 | 1.5 giây | Súng trường bắn liên thanh |
| **Rocket Launcher** | 100 | 0.5 phát/s | 1 | 5 | 2 giây | Bắn ngang, nổ bán kính 3m |
| **Lựu đạn (`G`)** | 30 | Theo lượt ném | 1 quả/lần | Tối đa 5 quả | Không | Nổ sau 3s, bán kính 3m |

### 2. Kẻ địch & Boss (`Module_Enemies`)

| Loại địch / Boss | HP | Hành vi & đòn tấn công |
|---|---:|---|
| **Lính bộ** (`Enemy_Rifle_Walk`) | 30 | Tuần tra, phát hiện người chơi và bắn đạn thẳng (`EnemyBullet`) |
| **Lính xe máy** (`Enemy_Biker`) | 70 | Lao tới húc gây sát thương va chạm |
| **Xe tăng** (`Enemy_Tank`) | 120 | Tuần tra và bắn đạn pháo quỹ đạo parabol (`MortarBullet`) |
| **Boss 1 — Viper** (`Boss_Level1`) | 600 | Phase 1 bắn đạn chùm; dưới 50% HP chuyển Phase 2 nhảy áp sát (`Boss1Jump`) & đấm cận chiến (`Boss1Melee`) |
| **Boss 2 — Cabrakan** (`Boss_Level2`) | 900 | Phase 1 thả `Boss2Pod`; dưới 50% HP mở Phase 2 bắn tia laser dọc (`Boss2Laser`) và tia tỏa từ lõi (`Boss2Core`) |
| **Boss 3 — PROJECT TITAN** (`Boss_Level3`) | 1500 | Laser mắt quét (`Boss3EyeLaser`), loạt tên lửa (`Boss3MissileBarrage`), dưới 50% HP vào Phase 2 quá tải & tay xung điện (`Boss3ShockArm`) |

### 3. Môi trường & Sự kiện màn chơi (`Module_Environment`)
- **Khóa màn hình (`EventLockTrigger` + `EventLockBarrier` + `WaveManager`):**
  - Khi Marco bước vào vùng khóa, camera cố định tại điểm khóa và dựng 2 rào chắn sát rìa khung hình.
  - Quái xuất hiện theo các đợt (`WaveManager`) và tự động tiến từ ngoài mép vào trong khung hình trước khi giao chiến.
  - Nếu người chơi mất mạng trong lúc đang khóa màn hình hoặc đấu Boss, camera tự mở khóa về lại Marco ở checkpoint, mở lại rào chắn và reset đợt quái / đấu trường Boss.
- **Checkpoint:** Bố trí checkpoint giữa màn, ngay trước khu vực Event Lock và ngay trước cửa Boss Arena ở cả 3 màn.
- **Thùng tiếp tế & Con tin:** Thùng gỗ (`BreakableObject`) chứa vật phẩm hồi máu (`+30 HP`) và đạn các loại vũ khí (bố trí sẵn dãy thùng tiếp tế ngay trước phòng Boss ở cả 3 màn). Con tin (`HostageController`) giải cứu bằng phím `E` để nhận vật phẩm thưởng.

### 4. Giao diện, Điều phối & Âm thanh (`Core/Managers` & `Module_SystemUI`)
- **Main Menu (`MainMenuController`):** Chiến dịch mới, Chọn màn chơi (mở khóa theo tiến độ `UnlockedMission`), Cài đặt âm lượng tổng (`MasterVolume`) & bảng Hướng dẫn phím thao tác, Thông tin nhóm, Thoát game.
- **HUD trong màn chơi (`GameHUD_Canvas.prefab` & `HUDController`):**
  - Góc trên trái: Tên nhân vật, số mạng, thanh HP, vũ khí hiện tại, số đạn / biểu tượng vô cực `∞`, số lựu đạn.
  - Góc trên phải: Tên nhiệm vụ (`ACTIVE MISSION`) và nút Pause.
  - Giữa phía trên: Thanh máu Boss (`BossHealthBox`) tự động hiện khi giao chiến Boss (`Viper`, `Cabrakan`, `PROJECT TITAN`).
  - Popup: `PausePanel`, `GameOverPanel`, `VictoryPanel` (hỗ trợ chuyển màn tiếp theo / chơi lại / về Main Menu).
- **Âm thanh (`AudioManager`):** Nhạc nền Main Menu, nhạc nền đấu Boss (`nhac_nen_danh_boss`), SFX bắn cho từng loại vũ khí (`Pistol`, `Shotgun`, `Rifle`, `Rocket Launcher`), ném lựu đạn, tiếng nổ (`Explosion`) và nút bấm UI.

---

## Cấu trúc thư mục

```text
MetalRebels/
├── .gitattributes
├── .gitignore
├── METAL REBELS.md                   # Tài liệu đề cương & thiết kế gốc
├── WORKFLOW.md                       # Quy ước hợp đồng & phối hợp nhóm
├── README.md
├── Packages/
│   ├── manifest.json
│   └── packages-lock.json
├── ProjectSettings/
└── Assets/
    ├── Settings/                     # URP 2D & InputSystem_Actions.inputactions
    └── _Project/
        ├── Core/
        │   ├── Data/                 # WeaponData.cs & ScriptableObject 4 vũ khí
        │   ├── Events/               # GameEvents.cs, PlayerEvents.cs
        │   ├── Interfaces/           # IDamageable.cs, IPickupCollector.cs
        │   ├── Managers/             # GameManager.cs
        │   └── Shared/               # AutoDestroyFX.cs, tài nguyên dùng chung
        ├── Game/
        │   └── Scenes/               # MainMenu.unity, Level_01.unity, Level_02.unity, Level_03.unity
        ├── Module_Player/            # Điều khiển, chiến đấu, đạn/nổ của Marco, sprites & animations
        ├── Module_Enemies/           # AI lính, xe tăng, 3 Boss, prefabs & animations
        ├── Module_Environment/       # CameraFollow2D, LevelManager, EventLock, WaveManager, Checkpoint, Hostage, Breakable
        └── Module_SystemUI/          # MainMenuController, HUDController, AudioManager, GameHUD_Canvas.prefab, Audio
```

---

## Kiến trúc giao tiếp giữa các module

Các module không phụ thuộc trực tiếp vào chi tiết nội bộ của nhau mà giao tiếp qua `Core`:

| Nguồn | Đích | Cơ chế giao tiếp |
|---|---|---|
| Đạn / Vụ nổ / Cận chiến | Player, Enemy, Boss, Thùng gỗ | Interface `IDamageable.TakeDamage(int)` |
| Vật phẩm (`ItemPickup`) | Player | Interface `IPickupCollector.TryCollect(PickupType, int)` |
| Player / Enemy / Boss | HUD & AudioManager | `PlayerEvents` (`OnHealthChanged`, `OnWeaponChanged`, `OnAmmoChanged`, `OnGrenadeChanged`, `OnWeaponFired`, `OnPlaySFX`, `OnBossBattleChanged`, `OnBossHealthChanged`, ...) |
| EventLock / Boss / Level | `LevelManager` & `GameManager` | `GameEvents` (`OnEventLockStart`, `OnEventLockCleared`, `OnBossKilled`, `OnGameOver`) nối tới `PlayerEvents` (`OnMissionCompleted`, `OnAllLivesLost`) |

---

## Phân công thành viên

| Thành viên | Mã sinh viên | Phụ trách chính |
|---|---|---|
| **Trương Quang Việt Hoàng** *(Nhóm trưởng)* | `2351060450` | `Module_Player/` — Nhân vật Marco, di chuyển, vũ khí, đạn, hiệu ứng nổ, nhận sát thương & hồi sinh, Main Menu, HUD, Pause/Victory/GameOver, GameManager và AudioManager 
| **Triệu Quang Hoàng** | `2351060449` | `Module_Enemies/` — Lính, xe, xe tăng, 3 Boss và hệ thống phase/đòn đánh |
| **Lê Hữu Hiệu** | `2351060446` | `Module_Environment/` & `Game/Scenes/` — Thiết kế 3 màn chơi, camera, Event Lock, wave quái, checkpoint, con tin, thùng tiếp tế |
| **Lê Thái Hiếu** | 

---

## Quy ước Git & Unity

- Luôn cài đặt và bật Git LFS (`git lfs install`) trước khi clone/pull.
- Commit asset Unity luôn đi kèm file `.meta` tương ứng; đổi tên hoặc di chuyển file bên trong Unity Editor để không mất GUID tham chiếu.
- Không commit các thư mục sinh tự động như `Library/`, `Temp/`, `Logs/`, `obj/`, `Build/`, `UserSettings/`.
- Khi làm tính năng mới, tách nhánh ngắn (`feature/...`, `fix/...`) và kiểm tra scene/prefab tránh xung đột YAML khi merge vào `main`.

---

## Tài liệu liên quan

- [WORKFLOW.md](./WORKFLOW.md): Quy chuẩn phối hợp, quyền sở hữu module và hợp đồng giao tiếp hệ thống.
- [METAL REBELS.md](./METAL%20REBELS.md): Đề cương chi tiết cốt truyện, gameplay và thông số thiết kế.
