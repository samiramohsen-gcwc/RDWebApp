namespace Template.ExternalServices.TaskServices
{
    public interface ITaskServicesConfiguration
    {
        string ServerRootAddress { get; }
        string ClientRootAddress { get; }
        string UserName { get; }
        string Password { get; }
        string GetUserIdByEmail { get; }
        string CreateTask { get;  }
        string GetTaskInfo { get; }
    }
}
