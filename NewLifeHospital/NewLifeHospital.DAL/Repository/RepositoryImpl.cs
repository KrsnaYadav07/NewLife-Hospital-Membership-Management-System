using NewLifeHospital.DAL.Data;
using NewLifeHospital.DAL.Model;

namespace NewLifeHospital.DAL.Repository
{
    public class RepositoryImpl : IRepository
    {
        private readonly PatientInfoDbContext _db;

        public RepositoryImpl(PatientInfoDbContext db)
        {
            _db = db;
        }

        public bool RegisterForMembership(PatientInfoDetail pObj)
        {
            try
            {
                _db.PatientInfo.Add(pObj);
                _db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateEmail(int RegistrationId, string EmailId)
        {
            try
            {
                var patient = _db.PatientInfo.Find(RegistrationId);

                if(patient != null)
                {
                    patient.EmailId = EmailId;
                    _db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public bool CancelMembership(int registrationId)
        {
            try
            {
                var patient = _db.PatientInfo.Find(registrationId);

                if (patient != null)
                {
                    _db.PatientInfo.Remove(patient);
                    _db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}
