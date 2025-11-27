using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DMS.DAL.Entities.Doctors;

namespace DMS.DAL.Entities.Clinics
{
    public class Clinic : ModelBase<int>
    {
        public string Name { get; set; }

        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    }
}
