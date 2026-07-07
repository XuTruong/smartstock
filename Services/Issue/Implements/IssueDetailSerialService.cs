using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using Services.Base.Interfaces;
using Services.Base.Implements;
using Repositories.Issue.Interfaces;
using BusinessObjects.Issue;
using Services.Issue.Interfaces;

namespace Services.Issue.Implements
{
    public class IssueDetailSerialService : GenericService<IssueDetailSerial>, IIssueDetailSerialService
    {
        private readonly IIssueDetailSerialRepository _repository;

        public IssueDetailSerialService(IIssueDetailSerialRepository repository, ILogger<IssueDetailSerialService> logger) : base(repository, logger)
        {
            _repository = repository;
        }
    }
}