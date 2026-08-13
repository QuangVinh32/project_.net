Controller    → nhận HTTP request
Validators    → kiểm tra dữ liệu
Mapping       → chuyển đổi DTO ↔ Entity
Service       → xử lý nghiệp vụ
Repository    → truy vấn dữ liệu
Persistence   → giao tiếp với Database /thế chốt lại nó 2 chức năng chính là connect db và ánh xạ các trường vào database  (khai báo mapping ngay trên entity bằng annotation)
Middleware    → xử lý request/response chung
Extensions    → mở rộng/tách cấu hình
Exceptions    → xử lý định nghĩa lỗi