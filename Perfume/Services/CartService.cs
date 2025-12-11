using Perfume.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Perfume.Services
{
    public class CartService
    {
        private PerfumeEntities1 db;

        public CartService()
        {
            db = new PerfumeEntities1();
        }

        public GioHang GetCart(int userId)
        {
            var cart = db.GioHangs.FirstOrDefault(x => x.MaKhachHang == userId);

            if (cart == null)
            {
                cart = new GioHang
                {
                    MaKhachHang = userId,
                    NgayTao = DateTime.Now
                };
                db.GioHangs.Add(cart);
                db.SaveChanges();
            }

            return cart;
        }

        public void AddToCart(int userId, int maBienThe, int soLuong)
        {
            var cart = GetCart(userId);

            var item = db.GioHangItems
                         .FirstOrDefault(x => x.GioHangId == cart.Id && x.MaBienThe == maBienThe);

            if (item == null)
            {
                item = new GioHangItem
                {
                    GioHangId = cart.Id,
                    MaBienThe = maBienThe,
                    SoLuong = soLuong
                };
                db.GioHangItems.Add(item);
            }
            else
            {
                item.SoLuong += soLuong;
            }

            db.SaveChanges();
        }

        public void RemoveItem(int userId, int maBienThe)
        {
            var cart = GetCart(userId);

            var item = db.GioHangItems
                .FirstOrDefault(x => x.GioHangId == cart.Id && x.MaBienThe == maBienThe);

            if (item != null)
            {
                db.GioHangItems.Remove(item);
                db.SaveChanges();
            }
        }

        public IEnumerable<GioHangItem> GetCartItems(int userId)
        {
            var cart = GetCart(userId);

            return db.GioHangItems
                .Where(x => x.GioHangId == cart.Id)
                .ToList();
        }
    }
}