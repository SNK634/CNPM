using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace CNPM.Controllers
{
    public class AccountController : Controller
    {
        private QuanLyRapPhimEntities db = new QuanLyRapPhimEntities();

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return View();
            }

            try
            {
                string passHash = GetMD5(password);
                var user = db.sp_DangNhap(username, passHash).FirstOrDefault();

                if (user != null)
                {
                    Session["UserID"] = user.IDTaiKhoan.ToString();
                    Session["Username"] = user.TenDangNhap;
                    Session["Role"] = user.Loai;

                    if (user.HoTen != null)
                    {
                        Session["UserFullName"] = user.HoTen;
                        Session["IDKhachHang"] = user.IDKhachHang.ToString();
                    }

                    if (user.Loai == "admin")
                    {
                        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }
                else
                {
                    ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không chính xác!";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Lỗi hệ thống: " + ex.Message;
            }

            return View();
        }

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(string username, string password, string confirmPassword, string fullname, string phone, string email)
        {
            if (password != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp.";
                return View();
            }


            KHACH_HANG kh = new KHACH_HANG();

            try
            {

                kh.HoTen = fullname;
                kh.SoDienThoai = phone;
                kh.Email = email;
                kh.MaKhach = ""; 
                kh.NgayDangKy = DateTime.Now;

                db.KHACH_HANG.Add(kh);
                db.SaveChanges(); 

                int status = db.sp_DangKyTaiKhoan(kh.IDKhachHang, username, GetMD5(password), "khach");


                if (status == -1)
                {

                    db.KHACH_HANG.Remove(kh);
                    db.SaveChanges();

                    ViewBag.Error = "Tên đăng nhập đã tồn tại. Vui lòng chọn tên khác.";
                    return View();
                }

                TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {

                if (kh.IDKhachHang > 0)
                {
                    try
                    {
                        var rac = db.KHACH_HANG.Find(kh.IDKhachHang);
                        if (rac != null) { db.KHACH_HANG.Remove(rac); db.SaveChanges(); }
                    }
                    catch { }
                }

                ViewBag.Error = "Đăng ký thất bại: " + ex.Message;
                return View();
            }
        }


        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        private string GetMD5(string str)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] fromData = Encoding.UTF8.GetBytes(str);
            byte[] targetData = md5.ComputeHash(fromData);
            string byte2String = null;

            for (int i = 0; i < targetData.Length; i++)
            {
                byte2String += targetData[i].ToString("x2");
            }
            return byte2String;
        }
    }
}