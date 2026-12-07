<div align="center">

# Mini Moving - Game Mô Phỏng Vận Chuyển & Sắp Xếp Hàng Hóa 2D

**Đề tài Niên luận ngành Kỹ thuật phần mềm (CT250E)**  
_Xây dựng Game mô phỏng vận chuyển và sắp xếp hàng hóa trong không gian 2D bằng Unity_  
Học kỳ 1 - Năm học 2026–2027 | Trường CNTT & TT - Đại học Cần Thơ

</div>

---

## 1. Demo Gameplay

<div align="center">

<img src="docs/media/gameplay-demo.gif" alt="Mini Moving Gameplay Demo" width="320" />

_Luồng chơi cốt lõi: Chọn đơn từ Bảng việc → Kéo-thả & xoay 90° (phím `R`) trên lưới 2D → Căn chỉnh khung `[Tmin, Tmax]` → Giao hàng._

</div>

---

## 2. Hình ảnh trong game

### Vòng lặp màn chơi chính

|                                Menu chính                                |                                Bảng việc                                 |                               Màn hình xếp hàng                                |
| :----------------------------------------------------------------------: | :----------------------------------------------------------------------: | :----------------------------------------------------------------------------: |
| <img src="docs/media/screen-mainmenu.png" alt="Main Menu" width="240" /> | <img src="docs/media/screen-jobboard.png" alt="Job Board" width="240" /> | <img src="docs/media/screen-packing.png" alt="Packing Gameplay" width="240" /> |

### Kinh tế, Nâng cấp & Hệ thống

|                                          Tổng kết ngày                                          |                             Cửa hàng nâng cấp                              |                                        Báo cáo doanh thu                                         |
| :---------------------------------------------------------------------------------------------: | :------------------------------------------------------------------------: | :----------------------------------------------------------------------------------------------: |
| <img src="docs/media/screen-result-summary.png" alt="Order Result & Day Summary" width="240" /> | <img src="docs/media/screen-upgrade.png" alt="Upgrade Shop" width="240" /> | <img src="docs/media/screen-report-settings.png" alt="Business Report & Settings" width="240" /> |

---

## 3. Giới thiệu đề tài

**Mini Moving** là trò chơi giải đố sắp xếp không gian 2D kết hợp mô phỏng quản trị thời gian và kinh tế vận chuyển theo tỷ lệ màn hình dọc `9:16`.

Điểm khác biệt cốt lõi của trò chơi là mô hình **Quỹ thời gian tĩnh hai lớp** thay cho đồng hồ đếm ngược thời gian thực:

- **Cấp Đơn hàng:** Người chơi kéo-thả và xoay $90^\circ$ (phím `R`) các món hàng lên lưới khoang xe sao cho vừa không gian, tổng thời gian xử lý danh nghĩa (`Total Job Time`) nằm trong khung mục tiêu `[Tmin, Tmax]` để đạt 5 sao, đồng thời đáp ứng các điều kiện riêng (`RequiredMinGold`, `RequiredItem`) và tối đa hóa giá trị (`$`).
- **Cấp Ngày làm việc:** Mỗi ngày trong chu kỳ **7 ngày làm việc** có một quỹ thời gian cố định (`Day Time Budget`), chỉ giảm dần khi xác nhận giao đơn, hướng tới mục tiêu tích lũy tối thiểu **\$5.000** sau khi hoàn tất Ngày 7.

---

## 4. Thông tin nhóm thực hiện

- **Giảng viên hướng dẫn:** ThS. Võ Huỳnh Trâm
- **Nhóm thực hiện:** Nhóm 06 (K49 - Kỹ thuật phần mềm)

| STT | Họ và tên            |   MSSV   |
| :-: | :------------------- | :------: |
|  1  | Võ Lê Tú Anh         | B2303796 |
|  2  | Nguyễn Ngọc Đức Phát | B2303840 |
|  3  | Lê Chí Lâm           | B2303825 |

---

## 5. Tính năng chính

- **Vòng lặp 7 ngày khép kín:** Main Menu → Hướng dẫn → Bảng việc → Sắp xếp hàng hóa → Kết quả đơn → Tổng kết ngày → Cửa hàng nâng cấp → Ngày mới (xét Thắng/Thua mốc `$5.000` cuối Ngày 7).
- **Bảng việc:** Tự động khóa/mở thẻ đơn theo quỹ thời gian còn lại (`DayTimeRemaining >= Tmin`) và ngưỡng sao uy tín cho đơn VIP (`TotalReputationStars >= RequiredStars`).
- **Sắp xếp khoang xe 2D:** Kéo-thả, xoay $90^\circ$ (`R`), gỡ hàng về khay chờ; tô màu xem trước ô lưới xanh/đỏ (`CanPlace`) và cập nhật thanh `TimeGauge` tức thời.
- **Đánh giá & Kinh tế:** Tính tiền thưởng (`$`) theo tổng giá trị hàng đã xếp; chấm 1–5 sao theo công thức làm tròn lên (`CEIL`, $K = 5$); xem **Báo cáo kinh doanh** (biểu đồ cột doanh thu & bảng lịch sử) từ Bảng việc hoặc Tổng kết ngày.
- **Cửa hàng nâng cấp:** Mở rộng quỹ thời gian ngày (`+30s`/cấp, tối đa 3 cấp) và mở rộng sức chứa khoang xe (`4x4` → `5x4` → `5x5` → `6x5`).
- **Lưu trữ & Cấu hình:** Tự động lưu/nạp tiến trình cục bộ qua `PlayerData.json` (cuối Ngày 1–6 và sau khi mua nâng cấp, xóa bản lưu sau Ngày 7, cách ly tệp hỏng `QuarantineSave()`); lưu âm lượng BGM/SFX bằng `PlayerPrefs`; cấu hình tĩnh bằng `ScriptableObject` hỗ trợ import từ `Items.csv`.
- **Tiện ích & Điều khiển:** Tạm dừng (`Esc`) tích hợp thanh trượt BGM/SFX, Cài đặt (kèm `Reset game`), Hướng dẫn 5 trang (`Mũi tên Trái/Phải`, `Esc`).

---

## 6. Công nghệ & Kiến trúc

- **Game Engine:** Unity 6 (`6000.3.23f1` - 2D URP)
- **Ngôn ngữ:** C# (.NET)
- **Kiến trúc phần mềm:**
  - **Kiến trúc 3 tầng & Hướng sự kiện (`EventBus` / `GameEvent`):** Tách biệt tầng hiển thị (`Ui/`), tầng xử lý nghiệp vụ (`Core/`, `Managers/`) và tầng lưu trữ (`Data/`).
  - **Thiết kế hướng dữ liệu:** `ScriptableObject` (`DayData`, `JobData`, `ItemData`, `UpgradeData`, `TutorialPageData`) kết hợp công cụ Editor (`ItemDataImporter`, `GameBalanceSetup`, `UpgradeDataAssetCreator`).

---

## 7. Cấu trúc thư mục chính

```text
CT239_ProjectGame/
├── Assets/_Project/
│   ├── _Scenes/                 # MainMenu.unity, PackingScene.unity, TestScenes/
│   ├── Animations/              # Animation & Animator Controller
│   ├── Art/                     # Sprites hàng hóa, UI, minh họa pixel art
│   ├── Audio/                   # BGM và hiệu ứng âm thanh (SFX)
│   ├── Data/                    # Items.csv
│   ├── Prefabs/                 # Prefabs UI (JobBoard, ItemView, DaySummary, Upgrade...)
│   ├── ScriptableObjects/       # Dữ liệu cấu hình Item, Job, Day, Upgrade
│   └── Scripts/
│       ├── Core/                # EventBus, GameEvent, DayManager
│       ├── Data/                # Models & ScriptableObject classes
│       ├── Editor/              # ItemDataImporter, GameBalanceSetup, UpgradeDataAssetCreator, SaveLoadChecks
│       ├── Managers/            # GridManager, JobEconomyManager, UpgradeManager, SaveLoadManager, AudioManager
│       ├── Tester/              # Scripts kiểm thử các module & DevCheatController
│       └── Ui/                  # Controllers cho các màn hình & popup UI
├── docs/media/                  # Ảnh chụp màn hình & GIF minh họa cho README
└── ProjectSettings/             # Cấu hình Unity project
```

---

## 8. Hướng dẫn cài đặt & Chạy dự án

1. **Yêu cầu môi trường:**
   - Cài đặt **Unity Hub** và **Unity Editor `6000.3.23f1`**.
   - Hệ điều hành Windows 10/11 (64-bit), sử dụng chuột và bàn phím.
2. **Clone repository:**
   ```bash
   git clone https://github.com/Atus229/CT239_ProjectGame.git
   ```
3. **Mở dự án:**
   - Mở **Unity Hub** → chọn **Add** → trỏ tới thư mục `CT239_ProjectGame` → mở bằng Unity `6000.3.23f1`.
4. **Chạy game trong Editor:**
   - Mở scene `Assets/_Project/_Scenes/MainMenu.unity`.
   - Chọn tỷ lệ Game View là **`9:16`** (ví dụ `1080x1920`) trước khi nhấn **Play**.

---

## 9. Tài liệu liên quan

- Repo Báo cáo tổng kết & Sơ đồ thiết kế: [KimgionDev/mini-moving-docs](https://github.com/KimgionDev/mini-moving-docs)
