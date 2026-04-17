using GlowCoreJsonQuery;
using Newtonsoft.Json;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;
namespace GlowCoreAPI.Utils
{
    public class JsonQueryDefinition : IJsonQueryDefinition
    {
        public class Builder
        {
            private IQueryModel queryModel = JsonConvert.DeserializeObject<IQueryModel>("{}");
            private SortModel sortModel = JsonConvert.DeserializeObject<SortModel>("{}");
            private bool orderFirst = false;
            private int total = int.MaxValue;

            public Builder SetQueryModel(string queryModel)
            {
                return this.SetQueryModel(JsonConvert.DeserializeObject<IQueryModel>(queryModel));
            }

            public Builder SetQueryModel(IQueryModel queryModel)
            {
                this.queryModel = queryModel;
                return this;
            }

            public Builder SetSortModel(string sortModel)
            {
                return this.SetSortModel(JsonConvert.DeserializeObject<SortModel>(sortModel));
            }

            public Builder SetSortModel(SortModel sortModel)
            {
                this.sortModel = sortModel;
                return this;
            }

            public Builder SetOrderFirst(bool orderFirst)
            {
                this.orderFirst = orderFirst;
                return this;
            }

            public Builder SetTotal(int total)
            {
                this.total = total;
                return this;
            }

            public IJsonQueryDefinition Build()
            {
                return new JsonQueryDefinition(queryModel, sortModel, orderFirst, total);
            }
        }

        private readonly IQueryModel queryModel;
        private readonly SortModel sortModel;
        private readonly bool orderFirst;
        private readonly int total;

        public IQueryModel QueryModel => queryModel;

        public SortModel SortModel => sortModel;

        public bool OrderFirst => orderFirst;

        public int Total => total;

        private JsonQueryDefinition(IQueryModel queryModel, SortModel sortModel, bool orderFirst, int total)
        {
            this.queryModel = queryModel;
            this.sortModel = sortModel;
            this.orderFirst = orderFirst;
            this.total = total;
        }

        public static Builder NewBuilder()
        {
            return new Builder();
        }
    }
}