using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Shop.Controllers
{
    public class ProductController : Controller
    {
        RepositoryFactory repositoryFactory = new RepositoryFactory();

        public ActionResult ShowGroups()
        {
            return PartialView(repositoryFactory.ProductGroupRepository.GetAll());
        }
    }
}