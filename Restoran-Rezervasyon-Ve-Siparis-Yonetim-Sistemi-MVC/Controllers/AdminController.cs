using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Restoran_Rezervasyon_ve_Siparis_Yonetim_Sistemi.Controllers
{
    public class AdminController : Controller
    {
        // GET: /Admin/Index
        // TODO: Backend team adds [Authorize] or Session["Admin"] check here
        public ActionResult Index()
        {
            return View();
        }

        // POST: /Admin/AcceptOrder
        [HttpPost]
        public ActionResult AcceptOrder(int orderId)
        {
            // TODO: Backend team updates Order status to "Onaylandı" in DB
            TempData["AdminMessage"] = $"#{orderId} numaralı sipariş onaylandı.";
            return RedirectToAction("Index");
        }

        // POST: /Admin/RejectOrder
        [HttpPost]
        public ActionResult RejectOrder(int orderId)
        {
            // TODO: Backend team updates Order status to "İptal Edildi" in DB
            TempData["AdminMessage"] = $"#{orderId} numaralı sipariş reddedildi.";
            return RedirectToAction("Index");
        }

        // POST: /Admin/UpdateReservation
        [HttpPost]
        public ActionResult UpdateReservation(int reservationId, string status)
        {
            // TODO: Backend team updates Reservation status in DB
            TempData["AdminMessage"] = $"#{reservationId} numaralı rezervasyon '{status}' olarak güncellendi.";
            return RedirectToAction("Index");
        }

        // POST: /Admin/ToggleProduct
        [HttpPost]
        public ActionResult ToggleProduct(int productId, bool isAvailable)
        {
            // TODO: Backend team toggles Product.IsAvailable in DB
            string durum = isAvailable ? "Mevcut" : "Tükendi";
            TempData["AdminMessage"] = $"Ürün durumu '{durum}' olarak güncellendi.";
            return RedirectToAction("Index");
        }

        // POST: /Admin/AddUser
        [HttpPost]
        public ActionResult AddUser(string fullName, string email, string role, string password)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                TempData["AdminError"] = "Lütfen tüm kullanıcı alanlarını doldurun.";
                return RedirectToAction("Index");
            }

            // TODO: Backend team hashes password and inserts User into DB
            TempData["AdminMessage"] = $"{fullName} ({role}) sisteme eklendi.";
            return RedirectToAction("Index");
        }

        // POST: /Admin/DeleteUser
        [HttpPost]
        public ActionResult DeleteUser(int userId)
        {
            // TODO: Backend team deletes User from DB
            TempData["AdminMessage"] = $"#{userId} numaralı kullanıcı sistemden silindi.";
            return RedirectToAction("Index");
        }
    }
}