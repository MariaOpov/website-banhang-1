using _FHS_Library_Management.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Security.Cryptography; 
using System.Text;                  

namespace _FHS_Library_Management.Controllers
{
    public class AccountController : Controller
    {
        private readonly FHS_DB_LibraryManagementContext _context;

        public AccountController(FHS_DB_LibraryManagementContext context)
        {
            _context = context;
        }

        [HttpGet] // Action này cho GET
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // Thêm ValidateAntiForgeryToken
        public async Task<IActionResult> Register(RegisterViewModel viewModel) // Thêm async Task
        {
            // 1. Kiểm tra validation (từ Data Annotations)
            if (ModelState.IsValid)
            {
                // 2. Kiểm tra Email đã tồn tại chưa
                if (await _context.Accounts.AnyAsync(a => a.Gmail == viewModel.Gmail))
                {
                    // Nếu email đã tồn tại, thêm lỗi vào ModelState
                    ModelState.AddModelError("Gmail", "Địa chỉ Email này đã được sử dụng.");
                    // Hiển thị lại form đăng ký với thông báo lỗi
                    return View(viewModel);
                }

                // 3. Tạo Salt và Hash Mật khẩu
                CreatePasswordHash(viewModel.Password, out byte[] passwordHash, out byte[] passwordSalt);

                // 4. Tạo đối tượng Account mới để lưu vào DB
                var account = new Account
                {
                    Gmail = viewModel.Gmail,
                    TenNguoiDung = viewModel.TenNguoiDung,
                    PasswordHash = passwordHash, // Lưu Hash
                    PasswordSalt = passwordSalt, // Lưu Salt
                    Role = "User",               // Mặc định vai trò là "User"
                                                 // NgayTao sẽ tự động có giá trị DEFAULT GETDATE() trong DB
                };

                // 5. Thêm account mới vào DbContext và Lưu vào Database
                _context.Accounts.Add(account);
                await _context.SaveChangesAsync(); // Thực thi lệnh INSERT

                // 6. Chuyển hướng đến trang Đăng nhập sau khi đăng ký thành công
                return RedirectToAction("Login");
            }

            // Nếu ModelState không hợp lệ, hiển thị lại form với các lỗi validation
            return View(viewModel);
        }


        [HttpGet] // Action này cho GET
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // Thêm ValidateAntiForgeryToken
        public async Task<IActionResult> Login(LoginViewModel viewModel) // Thêm async Task
        {
            // 1. Kiểm tra validation (từ Data Annotations)
            if (ModelState.IsValid)
            {
                // 2. Tìm tài khoản theo Email trong database
                var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Gmail == viewModel.Gmail);

                // 3. Kiểm tra tài khoản tồn tại VÀ xác thực mật khẩu
                if (account == null || !VerifyPasswordHash(viewModel.Password, account.PasswordHash, account.PasswordSalt))
                {
                    // Nếu không tìm thấy tài khoản hoặc mật khẩu sai
                    ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
                    // Hiển thị lại form đăng nhập với thông báo lỗi chung
                    return View(viewModel);
                }

                // 4. Đăng nhập thành công -> Lưu thông tin vào Session
                HttpContext.Session.SetString("UserId", account.Id.ToString()); // Lưu ID người dùng
                HttpContext.Session.SetString("Username", account.TenNguoiDung ?? account.Gmail); // Lưu Tên hoặc Gmail
                HttpContext.Session.SetString("UserRole", account.Role); // Lưu Vai trò (Admin/User)

                // (Tùy chọn: Xử lý RememberMe bằng cookie nếu cần)

                // 5. Chuyển hướng đến trang chủ sau khi đăng nhập thành công
                if(account.Role == "Admin")
                {
                    return RedirectToAction("Index", "Admin");
                } else
                {
                    return RedirectToAction("Index", "User");
                }

            }

            // Nếu ModelState không hợp lệ (ví dụ: chưa nhập email/password),
            // hiển thị lại form đăng nhập với các lỗi validation.
            return View(viewModel);
        }

        public IActionResult Logout()
        {
            // Xóa Session
            HttpContext.Session.Clear();
            // Chuyển hướng về trang chủ
            return RedirectToAction("Index", "Home");
        }

        // Hỗ trợ mật khẩu ở đây
        // Chỗ này Hash và Salt từ mật khẩu khi user/admin tạo mật khẩu
        private static void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            if (password == null) throw new ArgumentNullException("password");
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("Value cannot be empty or whitespace only string.", "password");

            using (var hmac = new HMACSHA512())
            {
                passwordSalt = hmac.Key; // Lấy Salt ngẫu nhiên được tạo bởi HMACSHA512
                passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password)); // Hash mật khẩu với Salt đó
            }
        }

        // Hàm kiểm tra mật khẩu nhập vào có khớp với Hash đã lưu không
        private static bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt)
        {
            if (password == null) throw new ArgumentNullException("password");
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("Value cannot be empty or whitespace only string.", "password");
            if (storedHash.Length != 64) throw new ArgumentException("Invalid length of password hash (64 bytes expected).", "passwordHash");
            if (storedSalt.Length != 128) throw new ArgumentException("Invalid length of password salt (128 bytes expected).", "passwordSalt");

            using (var hmac = new HMACSHA512(storedSalt)) // Dùng lại Salt đã lưu
            {
                var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password)); // Hash mật khẩu nhập vào
                // So sánh từng byte của hash mới tạo với hash đã lưu
                for (int i = 0; i < computedHash.Length; i++)
                {
                    if (computedHash[i] != storedHash[i]) return false; // Nếu khác => Sai mật khẩu
                }
            }

            return true; // Nếu giống hệt => Đúng mật khẩu
        }

        // Trang cá nhân
        // GET: /Account/Profile
        // Tuy là xem thông tin chi tiết như sản phẩm nhưng sẽ không cần tham số chi tiết như int id...
        public async Task<IActionResult> Profile()
        {
            // Lấy UserID từ Session trước
            var userIdString = HttpContext.Session.GetString("UserId");

            // Kiểm tra xem đã đăng nhập chưa (UserId có trong Session không)
            if(string.IsNullOrEmpty(userIdString))
            {
                // Nếu chưa đăng nhập, nó sẽ chuyển đến trang Account/Login
                return RedirectToAction("Login", "Account");
            }

            // Chuyển đổi UserId (string) thành int
            if(!int.TryParse(userIdString, out int userId))
            {
                // Xử lý lỗi nếu UserId trong Session không phải là số, tuy nhiên trường hợp này sẽ ít xảy ra hơn
                return RedirectToAction("Login", "Account");
            }

            // Lấy thông tin Account từ database dựa vào userId lấy từ Session
            var account = await _context.Accounts.FindAsync(userId);

            // Kiểm tra xem tài khoản có tồn tại 
            if(account == null)
            {
                // Có thể Session cũ nhưng tài khoản đã bị xá, thì sẽ xóa Session và trả về login
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Account");
            }

            // Gửi đối tượng Account đến View "Profile"
            return View(account);
        }

        // Sửa thông tin trong trang cá nhân
        // GET: /Account/EditProfile
        [HttpGet] // Chỉ định đây là action GET
        public async Task<IActionResult> EditProfile()
        {
            // 1. Lấy UserId từ Session
            var userIdString = HttpContext.Session.GetString("UserId");

            // 2. Kiểm tra xem đã đăng nhập chưa
            if (string.IsNullOrEmpty(userIdString))
            {
                return RedirectToAction("Login"); // Chưa đăng nhập -> Về trang Login
            }

            // 3. Chuyển đổi UserId sang int
            if (!int.TryParse(userIdString, out int userId))
            {
                HttpContext.Session.Clear(); // ID trong Session không hợp lệ -> Xóa Session
                return RedirectToAction("Login");
            }

            // 4. Lấy thông tin Account hiện tại từ database
            var account = await _context.Accounts.FindAsync(userId);

            // 5. Kiểm tra tài khoản tồn tại
            if (account == null)
            {
                HttpContext.Session.Clear(); // Tài khoản không tồn tại -> Xóa Session
                return RedirectToAction("Login");
            }

            // 6. Tạo ViewModel và đổ dữ liệu từ Account vào
            var viewModel = new EditProfileViewModel
            {
                Id = account.Id,
                Gmail = account.Gmail, // Email thường không cho sửa
                TenNguoiDung = account.TenNguoiDung,
                GioiThieu = account.GioiThieu,
                CurrentAvatar = account.AvatarNguoiDung // Lưu tên ảnh hiện tại
            };

            // 7. Gửi tên ảnh hiện tại sang View qua ViewBag (để hiển thị ảnh)
            ViewBag.CurrentAvatar = account.AvatarNguoiDung;

            // 8. Trả về View 'EditProfile.cshtml' với ViewModel
            return View(viewModel);
        }

        // POST: /Account/EditProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(EditProfileViewModel viewModel)
        {
            // Kiểm tra xem ID có khớp không (Id ẩn trong form)
            if (viewModel.Id == 0) // Hoặc kiểm tra xem có lấy đúng Id từ session không nếu cần bảo mật hơn
            {
                return NotFound();
            }

            // Bỏ qua validation cho file ảnh nếu không bắt buộc
            ModelState.Remove("AvatarFile");
            ModelState.Remove("Gmail"); // Bỏ qua validation cho Gmail vì không cho sửa

            if (ModelState.IsValid)
            {
                try
                {
                    // Lấy tài khoản hiện tại từ DB
                    var accountToUpdate = await _context.Accounts.FindAsync(viewModel.Id);
                    if (accountToUpdate == null)
                    {
                        return NotFound(); // Không tìm thấy tài khoản
                    }

                    string uniqueFileName = accountToUpdate.AvatarNguoiDung; // Giữ tên ảnh cũ

                    // Xử lý upload ảnh MỚI nếu có
                    if (viewModel.AvatarFile != null)
                    {
                        // Xóa ảnh cũ trên server (nếu có)
                        if (!string.IsNullOrEmpty(accountToUpdate.AvatarNguoiDung))
                        {
                            string oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "avatars", accountToUpdate.AvatarNguoiDung);
                            if (System.IO.File.Exists(oldFilePath))
                            {
                                System.IO.File.Delete(oldFilePath);
                            }
                        }

                        // Lưu ảnh mới (đặt vào thư mục avatars)
                        string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "avatars");
                        if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                        uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(viewModel.AvatarFile.FileName);
                        string newFilePath = Path.Combine(uploadsFolder, uniqueFileName);
                        using (var fileStream = new FileStream(newFilePath, FileMode.Create))
                        {
                            await viewModel.AvatarFile.CopyToAsync(fileStream);
                        }
                    } // Kết thúc xử lý ảnh

                    // Cập nhật thông tin từ ViewModel vào đối tượng lấy từ DB
                    accountToUpdate.TenNguoiDung = viewModel.TenNguoiDung;
                    accountToUpdate.GioiThieu = viewModel.GioiThieu;
                    accountToUpdate.AvatarNguoiDung = uniqueFileName; // Gán tên file mới (hoặc cũ)

                    // Đánh dấu đối tượng là đã thay đổi
                    _context.Update(accountToUpdate);
                    // Lưu thay đổi vào DB
                    await _context.SaveChangesAsync();

                    // Cập nhật lại tên trong Session nếu TenNguoiDung thay đổi
                    HttpContext.Session.SetString("Username", accountToUpdate.TenNguoiDung ?? accountToUpdate.Gmail);

                    // Chuyển hướng về trang Profile sau khi cập nhật thành công
                    return RedirectToAction("Profile");

                }
                catch (DbUpdateConcurrencyException)
                {
                    // Xử lý lỗi nếu có xung đột cập nhật (ít xảy ra với profile cá nhân)
                    if (!AccountExists(viewModel.Id)) // Cần tạo hàm AccountExists
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            // Nếu ModelState không hợp lệ, hiển thị lại form EditProfile
            // Gửi lại tên ảnh hiện tại qua ViewBag để hiển thị
            ViewBag.CurrentAvatar = viewModel.CurrentAvatar; // Lấy từ ViewModel đã gửi lên
            return View(viewModel);
        }

        // Hàm kiểm tra Account tồn tại (thêm vào cuối Controller nếu chưa có)
        private bool AccountExists(int id)
        {
            return _context.Accounts.Any(e => e.Id == id);
        }

    }
}