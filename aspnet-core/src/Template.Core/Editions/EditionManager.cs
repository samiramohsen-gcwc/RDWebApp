using App.Application.Editions;
using App.Application.Features;
using App.Domain.Repositories;
using App.Domain.Uow;

namespace Template.Editions
{
    public class EditionManager : AppEditionManager
    {
        public const string DefaultEditionName = "Standard";

        public EditionManager(
            IRepository<Edition> editionRepository,
            IAppZeroFeatureValueStore featureValueStore,
            IUnitOfWorkManager unitOfWorkManager) 
            : base(editionRepository, featureValueStore, unitOfWorkManager)
        {
        }
    }
}
