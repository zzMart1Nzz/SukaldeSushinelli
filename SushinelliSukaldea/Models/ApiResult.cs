namespace SushinelliSukaldea.Models
{
    public sealed class ApiResult
    {
        public bool Ondo { get; private set; }
        public string Mezu { get; private set; }

        private ApiResult(bool ondo, string mezu)
        {
            Ondo = ondo;
            Mezu = mezu;
        }

        public static ApiResult Ok(string mezua = null)
        {
            return new ApiResult(true, mezua);
        }

        public static ApiResult Fail(string mezua)
        {
            return new ApiResult(false, mezua);
        }
    }
}
