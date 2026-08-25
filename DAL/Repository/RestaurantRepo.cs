using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repository
{
    public class RestaurantRepo
    {
        ZeroHungerDbContext db;
        public RestaurantRepo(ZeroHungerDbContext db)
        {
            this.db = db;
        }

        public List<Restaurant> Get()
        {
            return db.Restaurants.ToList();
        }
        public Restaurant Get(int id)
        {
            return db.Restaurants.Find(id);
        }

        public bool Create(Restaurant r)
        {
            db.Restaurants.Add(r);
            return db.SaveChanges() > 0;
        }

        public bool Update(Restaurant r)
        {
            var ex = Get(r.RestId);
            ex.RestName = r.RestName;
            ex.RestAddress = r.RestAddress;
            ex.RestPhn = r.RestPhn;
            return db.SaveChanges() > 0;
        }
        public bool Delete(int id)
        {
            var ex = Get(id);
            db.Restaurants.Remove(ex);
            return db.SaveChanges() > 0;
        }
    }
}
