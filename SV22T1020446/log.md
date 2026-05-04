# Tạo Solutoion
Tạo solution có tên **SV22T1020714**
Bổ sung cho solution các project sau:
- **SV22T1020446.Admin:** project dùng ASP.NET Core MVC
- **SV22T1020446.Shop:** project dùng ASP.NET Core MVC
- **SV22T1020446.Models:** project dùng Class Library
- **SV22T1020446.Domain Models:** project dùng Class Library
- **SV22T1020446.BusinessLayers:** project dùng Class Library

# Thi?t k? Layout cho LiteCommerce.Admin
- S? d?ng theme AdminLTE4
- Thi?t k? file _Layout.cshtml
- Li�n k?t c�c ch?c n?ng d? ki?n tr�n Layout (Header, Siderbar)

# C�c Controlle, Action d? ki?n cho c�c ch?c n?ng
## Account: C�c ch?c n?ng li�n quan ??n t�i kho?n (c� nh�n)
- Account/Login (xong)
- Account/Logout (xong)
- Account/ChangePassword (xong)
- 
## Supplier: C�c ch?c n?ng li�n quan ??n nh� cung c?p
- Supplier/Index (xong)
	- Hi?u th? danh s�ch nh� cung c?p d??i d?ng b?ng, c� ph�n trang
	- T�m ki?m nh� cung c?p theo t�n
	- ?i?u h??ng ??n c�c ch?c n?ng b? sung, c?p nh?t, x�a nh� cung c?p
- Supplier/Create (xong)
- Supplier/Edit/{id} (xong)
- Supplier/Delete/{id}	(xong)

## Customer: C�c ch?c n?ng li�n quan ??n kh�ch h�ng
- Customer/Index (xong)
- Customer/Create (xong)
- Customer/Edit/{id} (xong)
- Customer/Delete/{id} (xong)
- Customer/ChangePassword/{id}

## Shipper: C�c ch?c n?ng li�n quan ??n ??n v? v?n chuy?n
- Shipper/Index (xong)
- Shipper/Create (xong)
- Shipper/Edit/{id} (xong)
- Shipper/Delete/{id} (xong)

## Employee: C�c ch?c n?ng li�n quan ??n nh�n vi�n
- Employee/Index (xong)
- Employee/Create (xong)
- Employee/Edit/{id} (xong)
- Employee/Delete/{id} (xong)
- Employee/ChangePassword/{id} (xong)
- Employee/ChangeRole/{id}

## Category: C�c ch?c n?ng li�n quan ??n danh m?c s?n ph?m
- Category/Index
- Category/Create
- Category/Edit/{id}
- Category/Delete/{id}

## Product: C�c ch?c n?ng li�n quan ??n s?n ph?m
- Product/Index
- Product/Detail/{id}
- Product/Create
- Product/Edit/{id}
- Product/Delete/{id}
- Product/ListAttribute/{id}
- Product/AddAttribute/{id}
- Product/EditAttribute/{id}?attributeId={attributeId}
- Product/DeleteAttribute/{id}?attributeId={attributeId}
- Product/ListPhoto/{id}
- Product/AddPhoto/{id}
- Product/EditPhoto/{id}?photoId={photoId}
- Product/DeletePhoto/{id}?photoId={photoId}
- ...
- ...
- ...
-
## Order: C�c ch?c n?ng li�n quan ??n ??n h�ng
