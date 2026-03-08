using App.Web.Models;
using Template.ExternalServices.TaskServices.Entities;
using System.Threading.Tasks;

namespace Template.ExternalServices.TaskServices
{
    public interface ITaskServicesClient
    {
        Task<long?> GetUserIdByEmail(string EmailAddress);
        Task<long> CreateTask(CreateOrUpdateTaskInput task);
        Task<TaskInfoOutput> GetTaskInfo(long taskId);
    }
}
