using Microsoft.Extensions.Logging;
using Services.Issue.Interfaces;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Issue.Interfaces;
using BusinessObjects.Issue;

namespace Services.Issue.Implements
{
    public class GoodsIssueDetailService : GenericService<GoodsIssueDetail>, IGoodsIssueDetailService
    {
        private readonly IGoodsIssueDetailRepository _repository;

        public GoodsIssueDetailService(IGoodsIssueDetailRepository repository, ILogger<GoodsIssueDetailService> logger) : base(repository, logger)
        {
            _repository = repository;
        }
    }
}