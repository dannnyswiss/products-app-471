using ProductsApp.Interfaces;
using System;

namespace ProductsApp.Models
{
    public class AlertService
    {
        private IAlertDAO _alertDAO;
        public AlertService(IAlertDAO _alertDAO)
        {
            this._alertDAO = _alertDAO;
        }


        public Guid RaiseAlert()
        {
            return _alertDAO.AddAlert(DateTime.Now);
        }

        public DateTime GetAlertTime(Guid id)
        {
            return _alertDAO.GetAlert(id);
        }
    }
}