# JavaScript Labs Portfolio — Phát triển ứng dụng Thương mại điện tử

Tổng hợp mã nguồn các bài tập thực hành JavaScript & jQuery thuộc học phần **Phát triển ứng dụng Thương mại điện tử**.

---

## 1. Thông tin sinh viên

| Thông tin | Chi tiết |
| :--- | :--- |
| **Họ và tên** | Phạm Đức Tài |
| **Mã số sinh viên** | `33241026156` |
| **Lớp học phần** | `VB2K27.4` |
| **Môn học** | Phát triển ứng dụng Thương mại điện tử |
| **GitHub cá nhân** | [https://github.com/cptkhang](https://github.com/cptkhang) |
| **GitHub Repository** | [https://github.com/CptKhang/PTUD-TMDT-Labs.git](https://github.com/CptKhang/PTUD-TMDT-Labs.git) |
| **GitHub Pages** | [https://cptkhang.github.io/PTUD-TMDT-Labs/JavaScript-Labs/](https://cptkhang.github.io/PTUD-TMDT-Labs/JavaScript-Labs/) |

---

## 2. Mục tiêu thực hành

Chuỗi bài thực hành (Lab 08 – Lab 10) giúp người học nắm vững kiến thức lập trình phía trình duyệt (client-side) và biết cách vận dụng JavaScript vào các bài toán giao diện thực tế trong website Thương mại điện tử:

- Rèn luyện tư duy lập trình cơ bản với biến, toán tử, điều kiện, vòng lặp, hàm, mảng và đối tượng.
- Làm chủ thao tác cây DOM, bắt sự kiện người dùng và kiểm tra dữ liệu đầu vào trên biểu mẫu (Form Validation).
- Sử dụng thư viện jQuery (Selectors, Events, Animation, GET Request) để xây dựng hiệu ứng tương tác mượt mà và cập nhật dữ liệu động.
- Tổ chức dự án gọn gàng theo đường dẫn tương đối để triển khai thuận tiện trên GitHub Pages.

---

## 3. Sơ đồ cây thư mục

```text
JavaScript-Labs/
├── index.html          # Trang chủ Portfolio cá nhân
├── README.md           # Tài liệu giới thiệu và hướng dẫn dự án
├── assets/
│   └── avatar.png      # Ảnh đại diện sinh viên
├── css/
│   └── style.css       # Stylesheet giao diện hiện đại, responsive
├── js/
│   └── main.js         # Script xử lý link GitHub, fallback avatar và menu mobile
├── Lab08/
│   └── index.html      # Lab 08 – Language Foundations: Hành trình Anh Hùng JS
├── Lab09/
│   └── index.html      # Lab 09 – DOM, Events & Form Validation
└── Lab10/
    └── index.html      # Lab 10 – jQuery & Ứng dụng tương tác TMĐT
```

---

## 4. Tóm tắt nội dung từng Lab

### Lab 08 – Language Foundations: Hành trình Anh Hùng JS
- **Trọng tâm:** Nền tảng ngôn ngữ JavaScript.
- **Nội dung chính:** Thực hành khai báo biến, toán tử, cấu trúc điều khiển rẽ nhánh và vòng lặp, tổ chức logic bằng hàm, mảng (Array) và đối tượng (Object) thông qua bối cảnh trò chơi nhập vai.

### Lab 09 – DOM, Events & Form Validation
- **Trọng tâm:** Tương tác trang web thuần JavaScript.
- **Nội dung chính:** Truy vấn và chỉnh sửa phần tử trên cây DOM, lắng nghe sự kiện từ chuột và bàn phím, đồng thời xây dựng cơ chế kiểm tra tính hợp lệ của dữ liệu biểu mẫu trước khi gửi.

### Lab 10 – jQuery & Ứng dụng tương tác TMĐT
- **Trọng tâm:** Thư viện jQuery và trải nghiệm người dùng TMĐT.
- **Nội dung chính:** Áp dụng bộ chọn (Selectors), xử lý sự kiện (Events), hiệu ứng chuyển động (Animation) và gửi yêu cầu `GET` để lấy dữ liệu hiển thị cho các thành phần tương tác sản phẩm/giỏ hàng.

---

## 5. Đường dẫn GitHub Pages & Repository

- **GitHub cá nhân:** [https://github.com/cptkhang](https://github.com/cptkhang)
- **GitHub Repository:** [https://github.com/CptKhang/PTUD-TMDT-Labs.git](https://github.com/CptKhang/PTUD-TMDT-Labs.git)
- **GitHub Pages:** [https://cptkhang.github.io/PTUD-TMDT-Labs/JavaScript-Labs/](https://cptkhang.github.io/PTUD-TMDT-Labs/JavaScript-Labs/)

---

## 6. Hướng dẫn truy cập & chạy thử

### Cách 1: Truy cập trực tuyến qua GitHub Pages
Mở trực tiếp địa chỉ [https://cptkhang.github.io/PTUD-TMDT-Labs/JavaScript-Labs/](https://cptkhang.github.io/PTUD-TMDT-Labs/JavaScript-Labs/) trên trình duyệt và điều hướng tới từng bài Lab từ trang chủ Portfolio.

### Cách 2: Mở trực tiếp trên trình duyệt (Local)
1. Clone repository về máy:
   ```bash
   git clone https://github.com/CptKhang/PTUD-TMDT-Labs.git
   ```
2. Mở file `JavaScript-Labs/index.html` bằng trình duyệt web bất kỳ (Chrome, Edge, Firefox) hoặc khởi chạy bằng tiện ích **Live Server** trong VS Code để trải nghiệm đầy đủ các liên kết tương đối.
3. Nhấp vào từng thẻ bài Lab trên trang chủ để chuyển tới `./Lab08/index.html`, `./Lab09/index.html` hoặc `./Lab10/index.html`.

### Cách 3: Cập nhật & Deploy lên GitHub Pages
1. Đẩy mã nguồn lên nhánh `main` của repository `https://github.com/CptKhang/PTUD-TMDT-Labs.git`.
2. Vào **Settings &rarr; Pages** trên GitHub, chọn nhánh `main` (thư mục `/ (root)`) và lưu lại.
3. Chờ GitHub Pages build xong, sau đó truy cập [https://cptkhang.github.io/PTUD-TMDT-Labs/JavaScript-Labs/](https://cptkhang.github.io/PTUD-TMDT-Labs/JavaScript-Labs/).
