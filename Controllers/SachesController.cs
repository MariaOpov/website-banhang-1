using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _FHS_Library_Management.Models;

namespace _FHS_Library_Management.Controllers
{
    public class SachesController : Controller
    {
        private readonly FHS_DB_LibraryManagementContext _context;

        public SachesController(FHS_DB_LibraryManagementContext context)
        {
            _context = context;
        }

        // GET: Saches
        public async Task<IActionResult> Index()
        {
            var fHS_DB_LibraryManagementContext = _context.Saches.Include(s => s.NhaXuatBan).Include(s => s.TacGia).Include(s => s.TheLoai);
            return View(await fHS_DB_LibraryManagementContext.ToListAsync());
        }

        // GET: Saches/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sach = await _context.Saches
                .Include(s => s.NhaXuatBan)
                .Include(s => s.TacGia)
                .Include(s => s.TheLoai)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sach == null)
            {
                return NotFound();
            }

            return View(sach);
        }

        // GET: Saches/Create
        [HttpGet]
        public IActionResult Create()
        {
            // Sửa SelectList để hiển thị Tên thay vì Id
            ViewData["NhaXuatBanId"] = new SelectList(_context.NhaXuatBans, "Id", "TenNxb");
            ViewData["TacGiaId"] = new SelectList(_context.TacGia, "Id", "TenTacGia");
            ViewData["TheLoaiId"] = new SelectList(_context.TheLoaiSaches, "Id", "TenTheLoai");

            // Trả về View với ViewModel trống
            return View(new SachViewModel());
        }

        // POST: Saches/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SachViewModel viewModel) // Nhận SachViewModel
        {
            // Bỏ qua kiểm tra ảnh nếu không bắt buộc
            ModelState.Remove("ImageFile");
            ModelState.Remove("CurrentHinhAnh"); // Không cần khi Create

            if (ModelState.IsValid)
            {
                string uniqueFileName = null; // Biến lưu tên file ảnh

                // 1. Xử lý upload ảnh (nếu có)
                if (viewModel.ImageFile != null)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "product-images");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(viewModel.ImageFile.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await viewModel.ImageFile.CopyToAsync(fileStream);
                    }
                }

                // 2. Tạo đối tượng Sach (model database) từ ViewModel
                Sach sach = new Sach
                {
                    TenSach = viewModel.TenSach,
                    GiaBan = viewModel.GiaBan,
                    TheLoaiId = viewModel.TheLoaiId,
                    TacGiaId = viewModel.TacGiaId,
                    NhaXuatBanId = viewModel.NhaXuatBanId,
                    MoTa = viewModel.MoTa,
                    TrongLuong = viewModel.TrongLuong,
                    HinhAnh = uniqueFileName // Gán tên file đã lưu
                };

                _context.Add(sach);
                await _context.SaveChangesAsync(); // Lưu lần 1 để lấy ID

                // 3. Tạo đối tượng ChiTiet_Sach
                ChiTietSach chiTiet = new ChiTietSach
                {
                    SachId = sach.Id, // Gán ID của Sách vừa tạo
                    SoTrang = viewModel.SoTrang,
                    LoaiBia = viewModel.LoaiBia,
                    NgayPhatHanh = viewModel.NgayPhatHanh.HasValue
                       ? DateOnly.FromDateTime(viewModel.NgayPhatHanh.Value)
                       : null,
                    KichThuoc = viewModel.KichThuoc,
                    DanhGia = viewModel.DanhGia
                    // NgayDang và SoLuongDaBan sẽ tự có giá trị DEFAULT
                };
                _context.Add(chiTiet);
                await _context.SaveChangesAsync(); // Lưu lần 2

                return RedirectToAction(nameof(Index)); // Chuyển về trang quản lý Sách
            }

            // Nếu ModelState không hợp lệ, nạp lại Dropdowns
            ViewData["NhaXuatBanId"] = new SelectList(_context.NhaXuatBans, "Id", "TenNxb", viewModel.NhaXuatBanId);
            ViewData["TacGiaId"] = new SelectList(_context.TacGia, "Id", "TenTacGia", viewModel.TacGiaId);
            ViewData["TheLoaiId"] = new SelectList(_context.TheLoaiSaches, "Id", "TenTheLoai", viewModel.TheLoaiId);
            return View(viewModel); // Trả về View Create với dữ liệu đã nhập và lỗi
        }

        // GET: Saches/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // 1. Tìm Sach và ChiTiet_Sach tương ứng
            var sach = await _context.Saches
                                 .Include(s => s.ChiTietSach) // Lấy kèm chi tiết
                                 .FirstOrDefaultAsync(s => s.Id == id);

            if (sach == null)
            {
                return NotFound();
            }

            // 2. Tạo ViewModel và đổ dữ liệu từ model database vào
            var viewModel = new SachViewModel
            {
                Id = sach.Id,
                TenSach = sach.TenSach,
                GiaBan = sach.GiaBan,
                TheLoaiId = sach.TheLoaiId,
                TacGiaId = sach.TacGiaId,
                NhaXuatBanId = sach.NhaXuatBanId,
                MoTa = sach.MoTa,
                TrongLuong = sach.TrongLuong,
                CurrentHinhAnh = sach.HinhAnh, 
                SoTrang = sach.ChiTietSach?.SoTrang,
                LoaiBia = sach.ChiTietSach?.LoaiBia,
                NgayPhatHanh = sach.ChiTietSach?.NgayPhatHanh.HasValue == true
                       ? sach.ChiTietSach.NgayPhatHanh.Value.ToDateTime(TimeOnly.MinValue)
                       : null,
                KichThuoc = sach.ChiTietSach?.KichThuoc,
                DanhGia = sach.ChiTietSach?.DanhGia
            };

            // 3. Chuẩn bị dữ liệu cho tất cả Dropdowns (chọn sẵn giá trị hiện tại)
            ViewData["TheLoaiId"] = new SelectList(_context.TheLoaiSaches, "Id", "TenTheLoai", viewModel.TheLoaiId);
            ViewData["TacGiaId"] = new SelectList(_context.TacGia, "Id", "TenTacGia", viewModel.TacGiaId);
            ViewData["NhaXuatBanId"] = new SelectList(_context.NhaXuatBans, "Id", "TenNxb", viewModel.NhaXuatBanId);

            // 4. Trả về View 'Edit.cshtml' với ViewModel đã có dữ liệu
            return View(viewModel);
        }

        // POST: Saches/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SachViewModel viewModel) // 1. Đổi tham số thành SachViewModel
        {
            // 2. Kiểm tra ID khớp
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            // 3. Bỏ qua validation cho file ảnh (nếu không bắt buộc)
            ModelState.Remove("ImageFile");
            ModelState.Remove("CurrentHinhAnh");

            if (ModelState.IsValid)
            {
                try
                {
                    // 4. Lấy bản ghi Sach hiện tại từ DB (bao gồm cả ChiTiet)
                    var sachToUpdate = await _context.Saches
                                                    .Include(s => s.ChiTietSach)
                                                    .FirstOrDefaultAsync(s => s.Id == id);

                    if (sachToUpdate == null)
                    {
                        return NotFound();
                    }

                    string uniqueFileName = sachToUpdate.HinhAnh; 

                    if (viewModel.ImageFile != null)
                    {
                        // Xóa ảnh cũ (nếu có)
                        if (!string.IsNullOrEmpty(sachToUpdate.HinhAnh))
                        {
                            string oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "product-images", sachToUpdate.HinhAnh);
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }

                        // Lưu ảnh mới
                        string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "product-images");
                        if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                        uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(viewModel.ImageFile.FileName);
                        string newFilePath = Path.Combine(uploadsFolder, uniqueFileName);
                        using (var fileStream = new FileStream(newFilePath, FileMode.Create))
                        {
                            await viewModel.ImageFile.CopyToAsync(fileStream);
                        }
                    } // Kết thúc xử lý ảnh mới

                    // 7. Cập nhật các thuộc tính của Sach từ ViewModel
                    sachToUpdate.TenSach = viewModel.TenSach;
                    sachToUpdate.GiaBan = viewModel.GiaBan;
                    sachToUpdate.TheLoaiId = viewModel.TheLoaiId;
                    sachToUpdate.TacGiaId = viewModel.TacGiaId;
                    sachToUpdate.NhaXuatBanId = viewModel.NhaXuatBanId;
                    sachToUpdate.MoTa = viewModel.MoTa;
                    sachToUpdate.TrongLuong = viewModel.TrongLuong;
                    sachToUpdate.HinhAnh = uniqueFileName; // Gán tên file mới (hoặc cũ)

                    // 8. Cập nhật hoặc Thêm mới ChiTiet_Sach
                    if (sachToUpdate.ChiTietSach != null)
                    {
                        // Nếu đã có chi tiết -> Cập nhật
                        sachToUpdate.ChiTietSach.SoTrang = viewModel.SoTrang;
                        sachToUpdate.ChiTietSach.LoaiBia = viewModel.LoaiBia;
                        // Xử lý chuyển đổi DateTime? sang DateOnly?
                        sachToUpdate.ChiTietSach.NgayPhatHanh = viewModel.NgayPhatHanh.HasValue
                                                              ? DateOnly.FromDateTime(viewModel.NgayPhatHanh.Value)
                                                              : null;
                        sachToUpdate.ChiTietSach.KichThuoc = viewModel.KichThuoc;
                        sachToUpdate.ChiTietSach.DanhGia = viewModel.DanhGia;
                        _context.Update(sachToUpdate.ChiTietSach); // Đánh dấu ChiTiet là đã sửa
                    }
                    else if (viewModel.SoTrang.HasValue || !string.IsNullOrEmpty(viewModel.LoaiBia) /*...thêm các đk khác nếu muốn*/)
                    {
                        // Nếu chưa có chi tiết mà người dùng nhập -> Thêm mới
                        ChiTietSach chiTiet = new ChiTietSach
                        {
                            SachId = sachToUpdate.Id, // Liên kết
                            SoTrang = viewModel.SoTrang,
                            LoaiBia = viewModel.LoaiBia,
                            NgayPhatHanh = viewModel.NgayPhatHanh.HasValue
                                           ? DateOnly.FromDateTime(viewModel.NgayPhatHanh.Value)
                                           : null,
                            KichThuoc = viewModel.KichThuoc,
                            DanhGia = viewModel.DanhGia
                        };
                        _context.Add(chiTiet); // Đánh dấu ChiTiet là mới
                    }

                    // Đánh dấu Sach chính là đã sửa
                    _context.Update(sachToUpdate);

                    // 9. Lưu tất cả thay đổi vào DB
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SachExists(viewModel.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index)); // Chuyển về trang quản lý
            }

            // 10. Sửa phần nạp lại Dropdown khi lỗi
            ViewData["NhaXuatBanId"] = new SelectList(_context.NhaXuatBans, "Id", "TenNxb", viewModel.NhaXuatBanId);
            ViewData["TacGiaId"] = new SelectList(_context.TacGia, "Id", "TenTacGia", viewModel.TacGiaId);
            ViewData["TheLoaiId"] = new SelectList(_context.TheLoaiSaches, "Id", "TenTheLoai", viewModel.TheLoaiId);
            return View(viewModel);
        }

        // GET: Saches/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Lấy Sach và các thông tin liên quan để hiển thị
            var sach = await _context.Saches
                .Include(s => s.TheLoai)     // Lấy tên Thể loại
                .Include(s => s.TacGia)      // Lấy tên Tác giả
                .Include(s => s.NhaXuatBan)  // Lấy tên NXB
                .FirstOrDefaultAsync(m => m.Id == id); // Tìm theo ID

            if (sach == null)
            {
                return NotFound();
            }

            // Gửi đối tượng sach đến View Delete.cshtml
            return View(sach);
        }

        // POST: Saches/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // 1. Tìm đối tượng chính cần xóa
            var sach = await _context.Saches.FindAsync(id);

            if (sach != null)
            {
                // 2. Tìm và xóa bản ghi ChiTiet_Sach liên quan (nếu có) TRƯỚC
                var chiTiet = await _context.ChiTietSaches.FindAsync(id); // ID của ChiTiet trùng ID Sach
                if (chiTiet != null)
                {
                    _context.ChiTietSaches.Remove(chiTiet);
                }

                // 3. Xóa file ảnh liên quan (nếu có) khỏi thư mục
                if (!string.IsNullOrEmpty(sach.HinhAnh))
                {
                    string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "product-images", sach.HinhAnh);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath); // Xóa file ảnh khỏi server
                    }
                }

                // 4. Đánh dấu Sach để xóa
                _context.Saches.Remove(sach);

                // 5. Lưu tất cả thay đổi (xóa ChiTiet và Sach) vào DB
                await _context.SaveChangesAsync();
            }

            // 6. Chuyển hướng về trang quản lý
            return RedirectToAction(nameof(Index));
        }

        private bool SachExists(int id)
        {
            return _context.Saches.Any(e => e.Id == id);
        }
    }
}
