<div align="center">

<!-- TODO: Chèn ảnh banner hoặc logo game vào đây (hoặc kéo-thả ảnh trực tiếp khi sửa trên GitHub) -->
<!-- <img src="docs/media/banner.png" alt="Mini Moving Banner" width="720" /> -->

# Mini Moving — 2D Cargo Packing & Time-Budget Simulation Game

**Đề tài Niên luận ngành Kỹ thuật phần mềm (CT250E)**  
*Xây dựng Game mô phỏng vận chuyển và sắp xếp hàng hóa trong không gian 2D bằng Unity*  
Học kỳ 1 — Năm học 2026–2027 | Trường CNTT & TT — Đại học Cần Thơ

</div>

---

## 1. Demo Gameplay

<div align="center">

<!-- Thay bằng GIF quay lại quá trình kéo-thả, xoay 90° bằng phím R và xác nhận giao hàng -->
<img src="docs/media/gameplay-demo.gif" alt="Mini Moving Gameplay Demo" width="320" />

*Luồng chơi cốt lõi: Chọn đơn từ Bảng việc → Kéo-thả & xoay 90° (phím `R`) trên lưới 2D → Căn chỉnh khung `[Tmin, Tmax]` → Giao hàng.*

</div>

---

## 2. Hình ảnh trong game (Screenshots)

### Vòng lặp màn chơi chính

| Menu chính & Hướng dẫn | Bảng việc (Job Board) | Màn hình xếp hàng (Packing) |
| :---: | :---: | :---: |
| <img src="docs/media/screen-mainmenu.png" alt="Main Menu" width="240" /> | <img src="docs/media/screen-jobboard.png" alt="Job Board" width="240" /> | <img src="docs/media/screen-packing.png" alt="Packing Gameplay" width="240" /> |
| *Giao diện khởi đầu & hướng dẫn 5 trang* | *Lọc đơn theo quỹ giờ & sao VIP* | *Lưới xe phía trên, khay chờ phía dưới* |

### Kinh tế, Nâng cấp & Hệ thống

| Kết quả & Tổng kết ngày | Cửa hàng nâng cấp (Upgrade) | Báo cáo & Cài đặt |
| :---: | :---: | :---: |
| <img src="docs/media/screen-result-summary.png" alt="Order Result & Day Summary" width="240" /> | <img src="docs/media/screen-upgrade.png" alt="Upgrade Shop" width="240" /> | <img src="docs/media/screen-report-settings.png" alt="Business Report & Settings" width="240" /> |
| *Đánh giá sao & mục tiêu \$5.000 sau 7 ngày* | *Mở rộng quỹ giờ & sức chứa khoang xe* | *Biểu đồ doanh thu & tùy chỉnh âm thanh* |

<!-- Tùy chọn thêm GIF phụ cho từng thao tác -->
<!--
<details>
<summary>Xem thêm GIF chi tiết các thao tác</summary>
<div align="center">

| Xoay 90° & gỡ hàng trên lưới | Mở khóa đơn VIP & nâng cấp xe |
| :---: | :---: |
| <img src="docs/media/gif-rotate-remove.gif" width="260" /> | <img src="docs/media/gif-upgrade-shop.gif" width="260" /> |

</div>
</details>
-->

---

## 3. Giới thiệu đề tài

**Mini Moving** là trò chơi giải đố sắp xếp không gian 2D (bin-packing) kết hợp mô phỏng quản trị thời gian và kinh tế vận chuyển theo tỷ lệ màn hình dọc `9:16`.

Điểm khác biệt cốt lõi của trò chơi là mô hình **Quỹ thời gian tĩnh hai lớp (Time-Budget Economy)** thay cho đồng hồ đếm ngược thời gian thực:
- **Cấp Đơn hàng (Job):** Người chơi kéo-thả và xoay $90^\circ$ (phím `R`) các món hàng lên lưới khoang xe sao cho vừa không gian, tổng thời gian xử lý danh nghĩa (`Total Job Time`) nằm trong khung mục tiêu `[Tmin, Tmax]` để đạt 5 sao, đồng thời đáp ứng các điều kiện riêng (`RequiredMinGold`, `RequiredItem`) và tối đa hóa giá trị (`$`).
- **Cấp Ngày làm việc (Day):** Mỗi ngày trong chu kỳ **7 ngày làm việc** có một quỹ thời gian cố định (`Day Time Budget`), chỉ giảm dần khi xác nhận giao đơn, hướng tới mục tiêu tích lũy tối thiểu **\$5.000** sau khi hoàn tất Ngày 7.

---

## 4. Thông tin nhóm thực hiện

- **Giảng viên hướng dẫn:** ThS. Võ Huỳnh Trâm
- **Nhóm thực hiện:** Nhóm 06 (K49 — Kỹ thuật phần mềm)

| STT | Họ và tên | MSSV |
| :---: | :--- | :---: |
| 1 | Võ Lê Tú Anh | B2303796 |
| 2 | Nguyễn Ngọc Đức Phát | B2303840 |
| 3 | Lê Chí Lâm | B2303825 |

---

## 5. Tính năng chính

- **Vòng lặp 7 ngày khép kín:** Main Menu → Hướng dẫn (5 trang) → Bảng việc → Sắp xếp hàng hóa → Kết quả đơn → Tổng kết ngày → Cửa hàng nâng cấp → Ngày mới (xét Thắng/Thua mốc `\$5.000` cuối Ngày 7).
- **Bảng việc (Job Board):** Tự động khóa/mở thẻ đơn theo quỹ thời gian còn lại (`DayTimeRemaining >= Tmin`) và ngưỡng sao uy tín cho đơn VIP (`TotalReputationStars >= RequiredStars`).
- **Sắp xếp khoang xe 2D:** Kéo-thả, xoay $90^\circ$ (`R`), gỡ hàng về khay chờ; tô màu xem trước ô lưới xanh/đỏ (`CanPlace`) và cập nhật thanh `TimeGauge` tức thời.
- **Đánh giá & Kinh tế:** Tính tiền thưởng (`$`) theo tổng giá trị hàng đã xếp; chấm 1–5 sao theo công thức làm tròn lên (`CEIL`, $K = 5$); xem **Báo cáo kinh doanh** (biểu đồ cột doanh thu & bảng lịch sử) từ Bảng việc hoặc Tổng kết ngày.
- **Cửa hàng nâng cấp (Upgrade Shop):** Mở rộng quỹ thời gian ngày (`+30s`/cấp, tối đa 3 cấp) và mở rộng sức chứa khoang xe (`4x4` → `5x4` → `5x5` → `6x5`).
- **Lưu trữ & Cấu hình:** Tự động lưu/nạp tiến trình cục bộ qua `PlayerData.json` (cuối Ngày 1–6 và sau khi mua nâng cấp, xóa bản lưu sau Ngày 7, cách ly tệp hỏng `QuarantineSave()`); lưu âm lượng BGM/SFX bằng `PlayerPrefs`; cấu hình tĩnh bằng `ScriptableObject` hỗ trợ import từ `Items.csv`.
- **Tiện ích & Điều khiển:** Tạm dừng (`Esc`) tích hợp thanh trượt BGM/SFX, Cài đặt (kèm `Reset game`), Hướng dẫn 5 trang (`Mũi tên Trái/Phải`, `Esc`).

---

## 6. Công nghệ & Kiến trúc

- **Game Engine:** Unity 6 (`6000.3.23f1` — 2D URP)
- **Ngôn ngữ:** C# (.NET)
- **Packages chính:** Universal Render Pipeline (`17.3.0`), Unity UI / uGUI (`2.0.0`), Input System (`1.20.0`), Test Framework (`1.6.0`)
- **Kiến trúc phần mềm:**
  - **3-Tier Layered Architecture + Event-Driven (`EventBus` / `GameEvent`):** Tách biệt tầng hiển thị (`Ui/`), tầng xử lý nghiệp vụ (`Core/`, `Managers/`) và tầng lưu trữ (`Data/`).
  - **Data-Driven Design:** `ScriptableObject` (`DayData`, `JobData`, `ItemData`, `UpgradeData`, `TutorialPageData`) kết hợp công cụ Editor (`ItemDataImporter`, `GameBalanceSetup`, `UpgradeDataAssetCreator`).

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
├── GDD.md                       # Tài liệu thiết kế game (Game Design Document)
├── SRS.md                       # Tài liệu đặc tả yêu cầu (Software Requirements Specification)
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

- [Game Design Document (GDD.md)](./GDD.md)
- [Software Requirements Specification (SRS.md)](./SRS.md)
- Repo Báo cáo tổng kết & Sơ đồ thiết kế: [KimgionDev/mini-moving-docs](https://github.com/KimgionDev/mini-moving-docs)
