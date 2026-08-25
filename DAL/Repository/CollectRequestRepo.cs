using DAL.EF;
using DAL.EF.Tables;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repository
{
    public class CollectRequestRepo
    {
        ZeroHungerDbContext db;
        public CollectRequestRepo(ZeroHungerDbContext db)
        {
            this.db = db;
        }

        public List<CollectRequest> Get()
        {
            return db.CollectRequests.ToList();
        }
        public CollectRequest Get(int id)
        {
            return db.CollectRequests.Find(id);
        }

        public bool Create(CollectRequest c)
        {
            db.CollectRequests.Add(c);
            return db.SaveChanges() > 0;
        }

        public bool Update(CollectRequest c)
        {
            var ex = Get(c.CId);
            ex.CollectedAt = c.CollectedAt;
            ex.CompletedAt = c.CompletedAt;
            ex.OrderStatus = c.OrderStatus;
            return db.SaveChanges() > 0;
        }
        public bool Delete(int id)
        {
            var ex = Get(id);
            db.CollectRequests.Remove(ex);
            return db.SaveChanges() > 0;
        }

    }
}
