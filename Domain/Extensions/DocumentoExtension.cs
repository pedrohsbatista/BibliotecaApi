namespace BibliotecaApi.Domain.Extensions
{
    public static class DocumentoExtension
    {
        public static string RemoverMascara(this string documento)
        {
            if (string.IsNullOrWhiteSpace(documento))
                return null;

            return new string(documento.Where(char.IsAsciiDigit).ToArray());
        }
    }
}