using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _FHS_Library_Management.Models;
using System.IO;

namespace _FHS_Library_Management.Controllers
{
    public class SanPhamVppsController : Controller
    {
        private readonly FHS_DB_LibraryManagementContext _context;

        public SanPhamVppsController(FHS_DB_LibraryManagementContext context)
        {
            _context = context;
        }

        // GET: SanPhamVpps
        public async Task<IActionResult> Index()
        {
            var fHS_DB_LibraryManagementContext = _context.SanPhamVpps.Include(s => s.IdloaiVppNavigation).Include(s => s.NhaSanXuat).Include(s => s.ThuongHieu);
            return View(await fHS_DB_LibraryManagementContext.ToListAsync());
        }

        // GET: SanPhamVpps/Details/5 
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) { return NotFound(); }

            var sanPhamVpp = await _context.SanPhamVpps
                .Include(s => s.IdloaiVppNavigation)
                .Include(s => s.NhaSanXuat)
                .Include(s => s.ThuongHieu)
                .Include(s => s.ChiTietSanPhamVpp)
                    .ThenInclude(ct => ct.MauSac)
                .Include(s => s.ChiTietSanPhamVpp)
                    .ThenInclude(ct => ct.ChatLieu)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (sanPhamVpp == null) { return NotFound(); }
            return View(sanPhamVpp);
        }

        // GET: SanPhamVPPs/Create
        public IActionResult Create()
        {
            // Chuẩn bị dữ liệu cho 5 dropdown list
            ViewData["IdloaiVpp"] = new SelectList(_context.LoaiVpphams, "Id", "TenLoaiVpp");
            ViewData["NhaSanXuatId"] = new SelectList(_context.NhaSanXuats, "Id", "TenNsx");
            ViewData["ThuongHieuId"] = new SelectList(_context.ThuongHieus, "Id", "TenThuongHieu");
            ViewData["MauSacId"] = new SelectList(_context.MauSacs, "Id", "TenMauSac");
            ViewData["ChatLieuId"] = new SelectList(_context.ChatLieus, "Id", "TenChatLieu");

            // Trả về View với ViewModel trống
            return View(new SanPhamVppViewModel());
        }

        // POST: SanPhamVPPs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SanPhamVppViewModel viewModel)
        {
            // Bỏ qua kiểm tra ảnh nếu không bắt buộc
            ModelState.Remove("ImageFile");

            if (ModelState.IsValid)
            {
                string uniqueFileName = null; 

                // 1. Xử lý upload ảnh (nếu có)
                if (viewModel.ImageFile != null)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "product-images"); // Lưu vào thư mục con
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(viewModel.ImageFile.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await viewModel.ImageFile.CopyToAsync(fileStream);
                    }
                }

                // 2. Tạo đối tượng SanPhamVpp (model database) từ ViewModel
                SanPhamVpp sanPhamVpp = new SanPhamVpp
                {
                    TenSpvpp = viewModel.TenSpvpp,
                    GiaSpvpp = viewModel.GiaSpvpp,
                    IdloaiVpp = viewModel.IdloaiVpp,
                    ThuongHieuId = viewModel.ThuongHieuId,
                    NhaSanXuatId = viewModel.NhaSanXuatId,
                    MoTaSpvpp = viewModel.MoTaSpvpp,
                    TrongLuongSpvpp = viewModel.TrongLuongSpvpp,
                    HinhAnhSpvpp = uniqueFileName 
                };

                _context.Add(sanPhamVpp);
                await _context.SaveChangesAsync(); 

                // 3. Tạo đối tượng ChiTiet_SanPhamVPP
                ChiTietSanPhamVpp chiTiet = new ChiTietSanPhamVpp
                {
                    Idspvpp = sanPhamVpp.Id, 
                    MauSacId = viewModel.MauSacId,
                    ChatLieuId = viewModel.ChatLieuId,
                    DanhGiaSpvpp = viewModel.DanhGiaSpvpp,
                    // NgayDang và SoLuongDaBan sẽ tự có giá trị DEFAULT
                };
                _context.Add(chiTiet);
                await _context.SaveChangesAsync(); // Lưu lần 2

                return RedirectToAction(nameof(Index)); // Chuyển về trang quản lý
            }

            // Nếu ModelState không hợp lệ, nạp lại 5 Dropdowns
            ViewData["IdloaiVpp"] = new SelectList(_context.LoaiVpphams, "Id", "TenLoaiVpp", viewModel.IdloaiVpp);
            ViewData["NhaSanXuatId"] = new SelectList(_context.NhaSanXuats, "Id", "TenNsx", viewModel.NhaSanXuatId);
            ViewData["ThuongHieuId"] = new SelectList(_context.ThuongHieus, "Id", "TenThuongHieu", viewModel.ThuongHieuId);
            ViewData["MauSacId"] = new SelectList(_context.MauSacs, "Id", "TenMauSac", viewModel.MauSacId);
            ViewData["ChatLieuId"] = new SelectList(_context.ChatLieus, "Id", "TenChatLieu", viewModel.ChatLieuId);
            return View(viewModel); // Trả về View Create với dữ liệu đã nhập và lỗi
        }

        // GET: SanPhamVPPs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // 1. Tìm SanPhamVpp và ChiTiet_SanPhamVPP tương ứng
            var sanPhamVpp = await _context.SanPhamVpps
                                         .Include(sp => sp.ChiTietSanPhamVpp) // Lấy kèm chi tiết
                                         .FirstOrDefaultAsync(sp => sp.Id == id);

            if (sanPhamVpp == null)
            {
                return NotFound();
            }

            // 2. Tạo ViewModel và đổ dữ liệu từ model database vào
            var viewModel = new SanPhamVppViewModel
            {
                Id = sanPhamVpp.Id,
                TenSpvpp = sanPhamVpp.TenSpvpp,
                GiaSpvpp = sanPhamVpp.GiaSpvpp,
                IdloaiVpp = sanPhamVpp.IdloaiVpp,
                ThuongHieuId = sanPhamVpp.ThuongHieuId,
                NhaSanXuatId = sanPhamVpp.NhaSanXuatId,
                MoTaSpvpp = sanPhamVpp.MoTaSpvpp,
                TrongLuongSpvpp = sanPhamVpp.TrongLuongSpvpp,
                // Lấy dữ liệu từ ChiTiet (dùng '?.' để tránh lỗi nếu ChiTiet là null)
                MauSacId = sanPhamVpp.ChiTietSanPhamVpp?.MauSacId,
                ChatLieuId = sanPhamVpp.ChiTietSanPhamVpp?.ChatLieuId,
                DanhGiaSpvpp = sanPhamVpp.ChiTietSanPhamVpp?.DanhGiaSpvpp
            };

            // 3. Gửi tên ảnh hiện tại sang View để hiển thị
            ViewBag.CurrentHinhAnh = sanPhamVpp.HinhAnhSpvpp;

            // 4. Chuẩn bị dữ liệu cho tất cả Dropdowns (giống Create GET)
            // Tham số cuối cùng là để chọn sẵn giá trị hiện tại
            ViewData["IdloaiVpp"] = new SelectList(_context.LoaiVpphams, "Id", "TenLoaiVpp", viewModel.IdloaiVpp);
            ViewData["NhaSanXuatId"] = new SelectList(_context.NhaSanXuats, "Id", "TenNsx", viewModel.NhaSanXuatId);
            ViewData["ThuongHieuId"] = new SelectList(_context.ThuongHieus, "Id", "TenThuongHieu", viewModel.ThuongHieuId);
            ViewData["MauSacId"] = new SelectList(_context.MauSacs, "Id", "TenMauSac", viewModel.MauSacId);
            ViewData["ChatLieuId"] = new SelectList(_context.ChatLieus, "Id", "TenChatLieu", viewModel.ChatLieuId);

            // 5. Trả về View 'Edit.cshtml' với ViewModel đã có dữ liệu
            return View(viewModel);
        }

        // POST: SanPhamVPPs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SanPhamVppViewModel viewModel)
        {
            // 1. Kiểm tra ID khớp
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            // Bỏ qua kiểm tra ảnh nếu không bắt buộc
            ModelState.Remove("ImageFile");

            if (ModelState.IsValid)
            {
                try
                {
                    // 2. Lấy bản ghi SanPhamVpp hiện tại từ DB (bao gồm cả ChiTiet)
                    var sanPhamVppToUpdate = await _context.SanPhamVpps
                                                    .Include(sp => sp.ChiTietSanPhamVpp)
                                                    .FirstOrDefaultAsync(sp => sp.Id == id);

                    if (sanPhamVppToUpdate == null)
                    {
                        return NotFound();
                    }

                    string uniqueFileName = sanPhamVppToUpdate.HinhAnhSpvpp; // Giữ lại tên file cũ mặc định

                    // 3. Xử lý upload ảnh MỚI (nếu có)
                    if (viewModel.ImageFile != null)
                    {
                        // Xóa ảnh cũ (nếu có)
                        if (!string.IsNullOrEmpty(sanPhamVppToUpdate.HinhAnhSpvpp))
                        {
                            string oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "product-images", sanPhamVppToUpdate.HinhAnhSpvpp);
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }

                        // Lưu ảnh mới (đặt vào thư mục product-images)
                        string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "product-images");
                        if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                        uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(viewModel.ImageFile.FileName);
                        string newFilePath = Path.Combine(uploadsFolder, uniqueFileName);
                        using (var fileStream = new FileStream(newFilePath, FileMode.Create))
                        {
                            await viewModel.ImageFile.CopyToAsync(fileStream);
                        }
                    } // Kết thúc xử lý ảnh mới

                    // 4. Cập nhật các thuộc tính của SanPhamVpp từ ViewModel
                    sanPhamVppToUpdate.TenSpvpp = viewModel.TenSpvpp;
                    sanPhamVppToUpdate.GiaSpvpp = viewModel.GiaSpvpp;
                    sanPhamVppToUpdate.IdloaiVpp = viewModel.IdloaiVpp;
                    sanPhamVppToUpdate.ThuongHieuId = viewModel.ThuongHieuId;
                    sanPhamVppToUpdate.NhaSanXuatId = viewModel.NhaSanXuatId;
                    sanPhamVppToUpdate.MoTaSpvpp = viewModel.MoTaSpvpp;
                    sanPhamVppToUpdate.TrongLuongSpvpp = viewModel.TrongLuongSpvpp;
                    sanPhamVppToUpdate.HinhAnhSpvpp = uniqueFileName; // Gán tên file mới (hoặc tên file cũ nếu không đổi)

                    // 5. Cập nhật hoặc Thêm mới ChiTiet_SanPhamVPP
                    if (sanPhamVppToUpdate.ChiTietSanPhamVpp != null)
                    {
                        // Nếu đã có chi tiết -> Cập nhật
                        sanPhamVppToUpdate.ChiTietSanPhamVpp.MauSacId = viewModel.MauSacId;
                        sanPhamVppToUpdate.ChiTietSanPhamVpp.ChatLieuId = viewModel.ChatLieuId;
                        sanPhamVppToUpdate.ChiTietSanPhamVpp.DanhGiaSpvpp = viewModel.DanhGiaSpvpp;
                        _context.Update(sanPhamVppToUpdate.ChiTietSanPhamVpp); // Đánh dấu ChiTiet là đã sửa
                    }
                    else if (viewModel.MauSacId.HasValue || viewModel.ChatLieuId.HasValue || viewModel.DanhGiaSpvpp.HasValue)
                    {
                        // Nếu chưa có chi tiết mà người dùng nhập -> Thêm mới
                        ChiTietSanPhamVpp chiTiet = new ChiTietSanPhamVpp
                        {
                            Idspvpp = sanPhamVppToUpdate.Id, // Liên kết với SanPhamVpp
                            MauSacId = viewModel.MauSacId,
                            ChatLieuId = viewModel.ChatLieuId,
                            DanhGiaSpvpp = viewModel.DanhGiaSpvpp
                        };
                        _context.Add(chiTiet); // Đánh dấu ChiTiet là mới
                    }

                    // Đánh dấu SanPhamVpp chính là đã sửa
                    _context.Update(sanPhamVppToUpdate);

                    // 6. Lưu tất cả thay đổi vào DB
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SanPhamVppExists(viewModel.Id)) // Đổi tên hàm kiểm tra nếu cần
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

            // Nếu ModelState không hợp lệ, nạp lại Dropdowns và trả về View với ViewModel
            ViewData["IdloaiVpp"] = new SelectList(_context.LoaiVpphams, "Id", "TenLoaiVpp", viewModel.IdloaiVpp);
            ViewData["NhaSanXuatId"] = new SelectList(_context.NhaSanXuats, "Id", "TenNsx", viewModel.NhaSanXuatId);
            ViewData["ThuongHieuId"] = new SelectList(_context.ThuongHieus, "Id", "TenThuongHieu", viewModel.ThuongHieuId);
            ViewData["MauSacId"] = new SelectList(_context.MauSacs, "Id", "TenMauSac", viewModel.MauSacId);
            ViewData["ChatLieuId"] = new SelectList(_context.ChatLieus, "Id", "TenChatLieu", viewModel.ChatLieuId);
            return View(viewModel);
        }



        // GET: SanPhamVPPs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Lấy SanPhamVpp và các thông tin liên quan để hiển thị
            var sanPhamVpp = await _context.SanPhamVpps
                .Include(s => s.IdloaiVppNavigation) // Lấy tên Loại VPP
                .Include(s => s.NhaSanXuat)          // Lấy tên Nhà sản xuất
                .Include(s => s.ThuongHieu)          // Lấy tên Thương hiệu
                .FirstOrDefaultAsync(m => m.Id == id); // Tìm theo ID

            if (sanPhamVpp == null)
            {
                return NotFound();
            }

            // Gửi đối tượng sanPhamVpp đến View Delete.cshtml
            return View(sanPhamVpp);
        }

        // POST: SanPhamVPPs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // 1. Tìm đối tượng chính cần xóa
            var sanPhamVpp = await _context.SanPhamVpps.FindAsync(id);

            if (sanPhamVpp != null)
            {
                // 2. Tìm và xóa bản ghi ChiTiet liên quan (nếu có) TRƯỚC
                // Vì ChiTiet có khóa 1-1, ID của nó chính là 'id'
                var chiTiet = await _context.ChiTietSanPhamVpps.FindAsync(id);
                if (chiTiet != null)
                {
                    _context.ChiTietSanPhamVpps.Remove(chiTiet);
                    // Không cần SaveChanges() ngay, EF Core sẽ xử lý thứ tự
                }

                // 3. Xóa file ảnh liên quan (nếu có) khỏi thư mục
                if (!string.IsNullOrEmpty(sanPhamVpp.HinhAnhSpvpp))
                {
                    string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "product-images", sanPhamVpp.HinhAnhSpvpp);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath); // Xóa file ảnh khỏi server
                    }
                }

                // 4. Đánh dấu SanPhamVpp để xóa
                _context.SanPhamVpps.Remove(sanPhamVpp);

                // 5. Lưu tất cả thay đổi (xóa ChiTiet và SanPhamVpp) vào DB
                await _context.SaveChangesAsync();
            }

            // 6. Chuyển hướng về trang quản lý
            return RedirectToAction(nameof(Index));
        }

        private bool SanPhamVppExists(int id)
        {
            return _context.SanPhamVpps.Any(e => e.Id == id);
        }
    }
}
