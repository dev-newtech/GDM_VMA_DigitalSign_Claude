
using Ngdm.App.Core.WebApi;
using Ngdm.App.Entities;
using Ngdm.App.ViewModels;
using Ngdm.App.ViewModels.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Ngdm.App.Web.WebApi
{
    public class WebApiPickerItemController : NeoWebApiController
    {
        public WebApiPickerItemController() : base()
        {

        }


        // GET api/<controller>
        [HttpGet]
        public VMPickerItem GetPickerItem(string itemType, decimal itemId, string itemMember = null)
        {
            string sqlSelect = null;
            string itemLibelle = null;
            using (EFDbContext _context = new EFDbContext())
            {
                switch (itemType.ToLower())
                {
                    case "oeuvre":
                        sqlSelect = $"select {itemMember}  from oeuvre where oeuv_id={itemId}";
                        break;
                    case "talent":
                        sqlSelect = $"SELECT TALE_PSEU_NOM +' '+TALE_PSEU_PREN FROM TALENT WHERE TALE_ID={itemId}";
                        break;
                }
                if (!string.IsNullOrEmpty(sqlSelect))
                    itemLibelle = _context.Database.SqlQuery<string>(sqlSelect).FirstOrDefault();
            }
            return new VMPickerItem
            {
                IdPicker = itemId,
                LibellePicker = itemLibelle
            };
        }
    }
}