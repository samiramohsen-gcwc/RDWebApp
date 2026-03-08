namespace Template.Authorization.Users.Profile.Dto
{
    public class GetSignatureOutput
    {
        public string Signature { get; set; }

        public GetSignatureOutput(string profilePicture)
        {
            Signature = profilePicture;
        }
    }
}
