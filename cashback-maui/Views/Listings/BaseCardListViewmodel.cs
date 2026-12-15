using System;
using System.Collections.Generic;
using System.Text;
using cashback_domain.Entities;

namespace cashback_maui.Views.Listings
{
    public abstract class BaseCardListViewmodel : BaseViewModel
    {
        protected readonly Dictionary<int, string> _mCCsIdsToNames = [];
        public IReadOnlyDictionary<int, string> MCCsIdsToNames { get => _mCCsIdsToNames; }

        protected readonly Dictionary<string, int> _mCCsNamesToIds = new(StringComparer.OrdinalIgnoreCase);
        public IReadOnlyDictionary<string, int> MCCsNamesToIds { get => _mCCsNamesToIds; }

        protected readonly IMCCLocalRepository _mccLocalRepo;

        protected BaseCardListViewmodel(IMCCLocalRepository mccLocalRepo)
        {
            _mccLocalRepo = mccLocalRepo;
        }

        public async Task SaveMCCAsync(IMCCEntity mCCEntity)
        {
            var mccWithId = await _mccLocalRepo.SaveAsync(mCCEntity);

            _mCCsIdsToNames[mccWithId.Id!.Value] = mccWithId.Name;
            _mCCsNamesToIds[mccWithId.Name.Trim()] = mccWithId.Id.Value;

        }

        protected async Task LoadMCCsAsyncUnsafe()
        {
            _mCCsIdsToNames.Clear();
            _mCCsNamesToIds.Clear();

            await foreach (var entity in _mccLocalRepo.GetAllEntriesAsync())
            {
                _mCCsIdsToNames[entity.Id.Value] = entity.Name;
                _mCCsNamesToIds[entity.Name.Trim()] = entity.Id.Value;
            }
        }
    }
}
