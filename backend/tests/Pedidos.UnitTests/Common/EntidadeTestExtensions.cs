using Pedidos.Domain.Common;

namespace Pedidos.UnitTests.Common;

public static class EntidadeTestExtensions
{
    public static T ComId<T>(this T entidade, int id)
        where T : Entity
    {
        typeof(Entity)
            .GetProperty(nameof(Entity.Id))!
            .SetValue(entidade, id);

        return entidade;
    }
}
