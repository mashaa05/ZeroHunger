using AutoMapper;
using BLL.Models;
using DAL.EF.Tables;
using DAL.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class RrestaurantService
    {
            RestaurantRepo repo;
            IMapper mapper;
            public RrestaurantService(RestaurantRepo repo, IMapper mapper)
            {
                this.repo = repo;
                this.mapper = mapper;
            }

            public List<RestaurantModel> Get()
            {
                var data = repo.Get();
                return mapper.Map<List<RestaurantModel>>(data);
            }

            public RestaurantModel Get(int id)
            {
                var data = repo.Get(id);
                return mapper.Map<RestaurantModel>(data);
            }

            public bool Create(RestaurantModel model)
            {
                var data = mapper.Map<Restaurant>(model);

                return repo.Create(data);
            }

            public bool Update(RestaurantModel model)
            {
                var data = mapper.Map<Restaurant>(model);
                return repo.Update(data);
            }


            public bool Delete(int id)
            {
                return repo.Delete(id);
            }

        }
    }
