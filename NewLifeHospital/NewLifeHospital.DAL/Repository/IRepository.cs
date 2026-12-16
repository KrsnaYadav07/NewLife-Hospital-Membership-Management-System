using NewLifeHospital.DAL.Model;

namespace NewLifeHospital.DAL.Repository
{
    public interface IRepository
    {
        public bool RegisterForMembership(PatientInfoDetail pObj);
        public bool CancelMembership(int registrationId);
        public bool UpdateEmail(int registrationId, string email);
    }
}
