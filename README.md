<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="Giao%20an/Content/Picture/Logo1.png">
  <img src="Giao%20an/Content/Picture/Logo.png" alt="Logo Ga Tay Ninh" width="380">
</picture>

# Website bán điện thoại

Một website quản lý cửa hàng bán điện thoại.<br>
Đồ án cho bộ môn Lập trình Website.<br>
<sub>Tham khảo theo <a href="https://cellphones.com.vn">cellphones.com.vn</a></sub>

![ASP.NET MVC 5](https://img.shields.io/badge/ASP.NET%20MVC-5.2.9-512BD4)
![.NET Framework 4.8](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4)
![Entity Framework 6](https://img.shields.io/badge/Entity%20Framework-6.4.4-6C3483)
![Database: Microsoft SQL Server](https://img.shields.io/badge/Database-Microsoft%20SQL%20Server-CC2927)
![Bootstrap 3](https://img.shields.io/badge/Bootstrap-3.4.1-7952B3)
[![License: MIT](https://img.shields.io/badge/License-MIT-2E7D32)](LICENSE)

[Tính năng](#tính-năng) •
[Cài đặt](#cài-đặt) •
[Sử dụng](#sử-dụng) •
[Cấu trúc dự án](#cấu-trúc-dự-án) •
[Cơ sở dữ liệu](#cấu-trúc-cơ-sở-dữ-liệu) •
[Xử lý sự cố](#xử-lý-sự-cố)

</div>

---

## Ảnh minh họa

![Trang chủ](documents/images/trang-chu.png)

| Danh sách sản phẩm | Chi tiết sản phẩm |
|:---:|:---:|
| ![Danh sách sản phẩm](documents/images/danh-sach.png) | ![Chi tiết sản phẩm](documents/images/chi-tiet.png) |
| **Giỏ hàng và thanh toán** | **Trang quản trị** |
| ![Giỏ hàng và thanh toán](documents/images/gio-hang.png) | ![Trang quản trị](documents/images/quan-tri.png) |

## Tính năng

### Khách hàng

- Xem sản phẩm bán chạy nhất và danh sách sản phẩm theo hãng, có phân trang (Mỗi trang 8 sản phẩm)
- Xem mô tả và thông số kỹ thuật của từng sản phẩm
- Thêm/xóa giỏ hàng
- Đặt đơn hàng, nhập mã giảm giá
- Đăng ký, đăng nhập, đăng xuất

### Quản trị viên

- Quản lý (thêm, sửa, xóa, tìm kiếm) danh mục, sản phẩm và mã giảm giá
- Xem đơn hàng và cập nhật trạng thái (Đang xử lý, đang giao hàng, hoàn thành hoặc hủy đơn)
- Tạo tài khoản mới

## Công nghệ

| Thành phần | Sử dụng |
|---|---|
| Ngôn ngữ | C#, HTML, CSS, JavaScript |
| Framework | ASP.NET MVC 5.2.9 trên .NET Framework 4.8 |
| Truy cập dữ liệu | Entity Framework 6.4.4 (Database First) |
| Cơ sở dữ liệu| Microsoft SQL Server |
| Giao diện | Razor, Bootstrap 3.4.1, jQuery 3.4.1 |
| Phân trang | PagedList.Mvc 4.5 |

## Cài đặt

### Yêu cầu

- Windows 10
- [Visual Studio 2022](https://aka.ms/vs/17/release/vs_community.exe) (phiên bản Community miễn phí)
- [Microsoft SQL Server](https://www.microsoft.com/sql-server/sql-server-downloads) (phiên bản Express miễn phí) và [SQL Server Management Studio](https://learn.microsoft.com/ssms/install/install) để chạy script

### Bước 1: Tải mã nguồn

Cài [Git](https://git-scm.com/downloads/win), mở Command Prompt tại thư mục muốn lưu rồi chạy:

```bat
git clone https://github.com/phathung2003/web-ban-dien-thoai.git
```

Nếu không dùng Git, nhấn **Code > Download ZIP** trên trang GitHub của dự án rồi giải nén.

> [!NOTE]
> Tên gốc của đồ án là "Giao an", nên file solution, thư mục mã nguồn và database đều mang tên này.

### Bước 2: Cài Visual Studio

1. Tải Visual Studio 2022 bản Community và mở bộ cài.
2. Ở tab **Workloads**, chọn **ASP.NET and web development**.
3. Nhấn **Install** và chờ cài xong.

### Bước 3: Cài SQL Server

1. Mở trang tải SQL Server, tìm bản **Express** và nhấn **Download now**.
2. Chạy file vừa tải, chọn kiểu cài **Basic**, đồng ý điều khoản rồi nhấn **Install**.
3. Khi cài xong, ghi lại **Instance name** hiện trên màn hình. Bản Express thường là `SQLEXPRESS`, khi đó tên server là `.\SQLEXPRESS`.
4. Tải và cài SQL Server Management Studio (SSMS).

### Bước 4: Khai báo cơ sở dữ liệu

> [!WARNING]
> Script sẽ **xóa database `GiaoAn`** nếu đã có rồi tạo lại từ đầu. Bỏ qua bước này nếu bạn muốn giữ dữ liệu hiện tại.

1. Mở SSMS và kết nối với các thông tin sau:

   | Mục | Giá trị |
   |---|---|
   | Server name | `.\SQLEXPRESS` |
   | Authentication | Windows Authentication |
   | Trust server certificate | Đánh dấu có |

2. Chọn **File > Open > File**, mở `Giáo án.sql`.
3. Nếu máy không có ổ `D:`, sửa hai đường dẫn `d:\GiaoAn.mdf` và `d:\GiaoAn.ldf` ở đầu file sang một thư mục đã có trên máy.
4. Nhấn **Execute** (<kbd>F5</kbd>).

Script tạo 6 bảng cùng dữ liệu mẫu: 3 tài khoản, 3 danh mục và 38 sản phẩm.

### Bước 5: Cấu hình kết nối

Bước này cho website biết cơ sở dữ liệu nằm ở đâu. Mở `Giao an/Web.config`, nhấn <kbd>Ctrl</kbd> + <kbd>F</kbd> tìm `data source`, rồi sửa giá trị cho đúng với SQL Server trên máy:

| SQL Server đang dùng | Giá trị cần điền |
|---|---|
| Bản Express | `data source=.\SQLEXPRESS` |
| Bản Developer, Standard (instance mặc định) | `data source=.` |

Chỉ sửa đến trước dấu `;` đầu tiên sau `data source`, giữ nguyên phần còn lại của dòng.

### Bước 6: Chạy ứng dụng

1. Mở `Giao an.sln` bằng Visual Studio.
2. Nhấn <kbd>Ctrl</kbd> + <kbd>F5</kbd>. Lần đầu cần có mạng để Visual Studio tải thư viện NuGet.
3. Nếu Visual Studio hỏi về chứng chỉ SSL của IIS Express, chọn **Yes**.

Trang chủ sẽ mở trên trình duyệt.

## Sử dụng

### Đăng nhập

Nhấn **Đăng nhập** trên menu, rồi nhập số điện thoại và mật khẩu của một tài khoản mẫu:

| Vai trò | Số điện thoại | Mật khẩu |
|---|---|---|
| Quản trị | `admin` | `admin` |
| Khách hàng (tài khoản thử) | `0900000001` | `123` |
| Bán hàng | `0900000002` | `123` |

Tài khoản quản trị vào thẳng trang quản lý sản phẩm sau khi đăng nhập, và là tài khoản duy nhất mở được các trang quản lý. Hai tài khoản còn lại có quyền như nhau: xem sản phẩm và đặt hàng.

### Các trang chính

Để mở trực tiếp một trang, thêm đường dẫn vào sau địa chỉ web, ví dụ `https://localhost:44386/Login/Login`.

| Đường dẫn | Trang | Quyền |
|---|---|---|
| `/` | Trang chủ | Mọi người |
| `/ProductDetail/ProductDetailMain` | Danh sách sản phẩm | Mọi người |
| `/ProductDetail/SearchPrice` | Tìm sản phẩm theo khoảng giá (chưa có trên thanh) | Mọi người |
| `/ShoppingCart/ShowCart` | Giỏ hàng | Mọi người |
| `/Login/Login` | Đăng nhập | Mọi người |
| `/Login/Register` | Đăng ký | Mọi người |
| `/Product/ProductMain` | Quản lý sản phẩm | Quản trị |
| `/Category/CategoryMain` | Quản lý danh mục | Quản trị |
| `/OrderDetail/OrderMain` | Quản lý đơn hàng | Quản trị |
| `/Sale/SaleMain` | Quản lý mã giảm giá (chưa có trên thanh) | Quản trị |

### Tạo mã giảm giá

Dữ liệu mẫu chưa có mã giảm giá. Để tạo mã, đăng nhập bằng tài khoản quản trị, mở `/Sale/SaleMain`, nhấn **Create New** rồi điền:

| Ô | Ý nghĩa |
|---|---|
| `SaleName` | Mã khách nhập khi đặt hàng |
| `Condition` | Số tiền được giảm, tính bằng đồng |
| `SaleInventory` | Số lượt dùng |

Mã chỉ dùng được trong ngày tạo. Muốn dùng lâu hơn, sửa cột `Expired` của bảng `Sale` trong SSMS.

## Cấu trúc dự án

```text
.
├── Giao an.sln            # Mở file này bằng Visual Studio
├── Giáo án.sql            # Script tạo cơ sở dữ liệu và dữ liệu mẫu
├── documents/             # Tài liệu của đồ án
│   ├── images/            # Ảnh dùng trong README
│   └── reports/           # Báo cáo đồ án
├── packages/              # Thư viện NuGet (tự tải về khi build)
└── Giao an/               # Mã nguồn
    ├── App_Start/         # Route, bundle, bộ lọc quyền quản trị
    ├── Controllers/       # Xử lý yêu cầu
    ├── Models/            # Lớp ánh xạ cơ sở dữ liệu và giỏ hàng
    ├── Views/             # Giao diện Razor
    ├── Content/           # CSS, hình ảnh, JavaScript của trang
    ├── Scripts/           # jQuery, Bootstrap
    └── Web.config         # Cấu hình và chuỗi kết nối
```

| Controller | Nhiệm vụ |
|---|---|
| `HomeController` | Trang chủ |
| `LoginController` | Đăng ký, đăng nhập, đăng xuất |
| `ProductDetailController` | Danh sách và chi tiết sản phẩm cho khách, tìm theo khoảng giá |
| `ShoppingCartController` | Giỏ hàng, thanh toán |
| `ProductController` | Quản lý sản phẩm |
| `CategoryController` | Quản lý danh mục |
| `OrderDetailController` | Quản lý đơn hàng, danh sách bán chạy |
| `SaleController` | Quản lý mã giảm giá |

## Cấu trúc cơ sở dữ liệu

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="documents/images/so-do-database-toi.svg">
  <img src="documents/images/so-do-database-sang.svg" alt="Sơ đồ quan hệ giữa sáu bảng Account, Category, Product, Sale, Order và OrderDetail">
</picture>

Khách chưa đăng nhập vẫn đặt được hàng, nên đơn hàng có thể không gắn với tài khoản nào. Mã giảm giá cũng không bắt buộc.

| Bảng | Nội dung |
|---|---|
| `Account` | Tài khoản, vai trò, tổng tiền đã chi |
| `Category` | Danh mục theo hãng |
| `Product` | Giá, tồn kho, số lượng đã bán, thông số kỹ thuật |
| `Sale` | Mã giảm giá, số tiền giảm, ngày hết hạn, số lượt còn lại |
| `Order` | Người nhận, địa chỉ giao hàng, tổng tiền, trạng thái đơn |
| `OrderDetail` | Sản phẩm, số lượng và giá trong từng đơn hàng |

## Xử lý sự cố

| Hiện tượng | Cách xử lý |
|---|---|
| Script báo lỗi đường dẫn hoặc `Access is denied` với `d:\GiaoAn.mdf` | Máy không có ổ `D:` hoặc SQL Server không có quyền ghi vào đó. Sửa hai đường dẫn `.mdf` và `.ldf` ở đầu file `Giáo án.sql` sang thư mục khác. |
| SSMS báo lỗi chứng chỉ khi kết nối | Đánh dấu chọn **Trust server certificate** ở cửa sổ kết nối. |
| Web báo không kết nối được SQL Server | Kiểm tra `data source` trong `Web.config` trùng với server đã chạy script ở bước 4. Nếu dùng bản Express, mở **Services** trong Windows và kiểm tra dịch vụ **SQL Server (SQLEXPRESS)** đang chạy. |
| Build báo thiếu gói NuGet | Trong Visual Studio, nhấn chuột phải vào Solution, chọn **Restore NuGet Packages**. |
| Web báo `Could not find a part of the path '...\bin\roslyn\csc.exe'` | Chọn **Build > Rebuild Solution** rồi chạy lại. Nếu vẫn lỗi, đóng và mở lại Visual Studio rồi Rebuild lần nữa. |
| Ảnh sản phẩm không hiện | Ảnh mẫu lấy từ link ngoài, cần có kết nối mạng. |
| Sửa sản phẩm báo "Chỉnh sửa thất bại" | Điền đủ các ô bắt buộc. Nếu đang chọn "Tải hình lên" thì chọn lại ảnh, hoặc chuyển sang "Link". |

## Tác giả

**Nguyễn Phát Hưng**

Đồ án hoàn thành ngày 28/11/2022. 
<br>Cảm ơn Nguyễn Minh Trí, Lưu Chí Cường, Trần Duy Khương đã hỗ trợ trong quá trình thực hiện đồ án này.

## Giấy phép

Mã nguồn được phát hành theo [giấy phép MIT](LICENSE).
