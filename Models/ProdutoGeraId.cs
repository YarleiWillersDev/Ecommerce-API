namespace ECommerce.Api.Models
{
    public static class ProdutoGeraId
    {

        private static long _ultimoId = 0;

        public static long GerarProximoId()
        {
            return Interlocked.Increment(ref _ultimoId);
        }

    }
}
