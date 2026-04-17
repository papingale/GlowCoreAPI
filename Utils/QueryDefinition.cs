using GlowCoreJsonQuery;
using GlowCoreJsonQuery.Query.Model;
using GlowCoreJsonQuery.Sort;
using Newtonsoft.Json;

namespace GlowCoreAPI.Utils
{
    public class QueryDefinition : IQueryDefinition
    {
        public class Builder
        {
            private IQueryModel queryModel = JsonConvert.DeserializeObject<IQueryModel>("{}");
            private SortModel sortModel = JsonConvert.DeserializeObject<SortModel>("{}");
            private bool paging = true;
            private int limit = 0;
            private int offset = 0;
            private string fields = "";
            private bool distinct = false;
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

            public Builder SetPaging(bool paging)
            {
                this.paging = paging;
                return this;
            }

            public Builder SetLimit(int limit)
            {
                this.limit = limit;
                return this;
            }

            public Builder SetOffset(int offset)
            {
                this.offset = offset;
                return this;
            }

            public Builder SetFields(string fields)
            {
                this.fields = fields.Trim();
                return this;
            }

            public Builder SetDistinct(bool distinct)
            {
                this.distinct = distinct;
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

            public IQueryDefinition Build()
            {
                return new QueryDefinition(queryModel, sortModel, paging, limit, offset, fields, distinct, orderFirst, total);
            }
        }

        private readonly IQueryModel queryModel;
        private readonly SortModel sortModel;
        private readonly bool paging;
        private readonly int limit;
        private readonly int offset;
        private readonly string fields;
        private readonly bool distinct;
        private readonly bool orderFirst;
        private readonly int total;

        public IQueryModel QueryModel => queryModel;

        public SortModel SortModel => sortModel;

        public bool Paging => paging;

        public int Limit => limit;

        public int Offset => offset;

        public string Fields => fields;

        public bool Distinct => distinct;

        public bool OrderFirst => orderFirst;

        public int Total => total;

        public bool IsFieldSelection => Fields.Length != 0;

        private QueryDefinition(IQueryModel queryModel,
            SortModel sortModel,
            bool paging,
            int limit,
            int offset,
            string fields,
            bool distinct,
            bool orderFirst, int total)
        {
            this.queryModel = queryModel;
            this.sortModel = sortModel;
            this.paging = paging;
            this.limit = limit;
            this.offset = offset;
            this.fields = fields;
            this.distinct = distinct;
            this.orderFirst = orderFirst;
            this.total = total;
        }

        public static Builder NewBuilder()
        {
            return new Builder();
        }
    }
}