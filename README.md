# BỆNH VIỆN ĐÔNG THƯƠNG

# PHÂN CÔNG VÀ CHỨC NĂNG CHÍNH

## Đề tài: Thiết kế hệ thống quản lý Bệnh viện Đông Thương

Ứng dụng Desktop xây dựng bằng **C# Windows Forms (.NET)**, kết nối **Microsoft SQL Server** (CSDL: `QuanLyBenhVienDB`) qua **ADO.NET (`Microsoft.Data.SqlClient`)**. Hệ thống được tổ chức thành bốn dự án **DTO, DAL, BUS, GUI**.

## 1. Thành viên thực hiện

| STT | Họ và tên | Phân mảng phụ trách | Các chức năng chính |
|:---:|---|---|---|
| 01 | **Nguyễn Trung Hiếu** | **Toàn bộ đề tài: Quản lý Bệnh viện Đông Thương** | 1. Tiếp nhận bệnh nhân, cập nhật hồ sơ và lập phiếu khám (`FrmTiepNhan`)<br>2. Quản lý hồ sơ bệnh án, chẩn đoán và khám bệnh (`FrmKhamBenh`)<br>3. Kê đơn thuốc điện tử, chọn thuốc và xác định số lượng, liều dùng<br>4. Quản lý danh mục thuốc: thêm, sửa, xóa, tìm kiếm (`FrmKhoThuoc`)<br>5. Lập phiếu nhập kho và theo dõi số lượng tồn kho thuốc<br>6. Quản lý phòng, giường bệnh và trạng thái sử dụng<br>7. Tổng hợp chi phí khám, thuốc, giường; tính giảm trừ BHYT, thanh toán và in hóa đơn (`FrmVienPhi`)<br>8. Quản lý nhân viên, bác sĩ, tài khoản và phân quyền sử dụng<br>9. Thống kê doanh thu viện phí, lượt khám và tồn kho thuốc |

> **Ghi chú:** Tài liệu gốc xác định Nguyễn Trung Hiếu là người thực hiện đề tài; không có phân công theo nhiều thành viên. Các chức năng trên được tổng hợp từ các nhóm yêu cầu chức năng và phần thiết kế hệ thống.

## 2. Nhóm chức năng chính

### 2.1. Tiếp nhận bệnh nhân và khám bệnh

- Đăng ký, cập nhật và tìm kiếm thông tin bệnh nhân.
- Lập phiếu khám và phân phòng khám.
- Ghi chép chẩn đoán, tiền sử bệnh lý và lưu hồ sơ bệnh án.
- Kê đơn thuốc điện tử từ danh mục thuốc.

### 2.2. Quản lý kho thuốc và giường bệnh

- Thêm, sửa, xóa, tìm kiếm thuốc; quản lý đơn vị tính và đơn giá.
- Nhập kho, theo dõi số lượng tồn và cập nhật tồn kho khi cấp phát thuốc.
- Quản lý phòng, giường và trạng thái trống hoặc đang có bệnh nhân.

### 2.3. Viện phí và quản trị hệ thống

- Tổng hợp tiền khám, tiền thuốc và tiền giường.
- Tính giảm trừ BHYT, thanh toán và xuất hóa đơn viện phí.
- Quản lý nhân sự và phân quyền tài khoản: Admin, Bác sĩ, Dược sĩ, Thu ngân/Lễ tân.
- Báo cáo doanh thu, lượt khám và tồn kho dược phẩm.

## 3. Công nghệ và kiến trúc

- **Ngôn ngữ:** C# (.NET)
- **Giao diện:** Windows Forms (`GUI`)
- **Cơ sở dữ liệu:** Microsoft SQL Server, `QuanLyBenhVienDB`
- **Kết nối:** ADO.NET, `Microsoft.Data.SqlClient`
- **DTO:** Đối tượng truyền dữ liệu như bệnh nhân, thuốc, đơn thuốc, hóa đơn.
- **DAL:** Kết nối cơ sở dữ liệu và thực hiện thao tác dữ liệu.
- **BUS:** Kiểm tra điều kiện và xử lý nghiệp vụ.
- **GUI:** Các Forms tương tác với người dùng.
