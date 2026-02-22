using System;
using System.Collections.Generic;
using System.Text;

namespace Causelists.Common.DTO
{
    public enum RepositoryActionStatus
    {
        Ok,
        Created,
        Updated,
        NotFound,
        Deleted,
        NothingModified,
        Error
    }
}
