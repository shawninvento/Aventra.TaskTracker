using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Aventra.TaskTracker.Core.Models
{
    public abstract class ManagerResponse<TStatus>
        where TStatus : struct, Enum
    {
        public required TStatus Status { get; init; }
        public abstract bool IsSuccessful { get; }
        public IReadOnlyList<ValidationError> ValidationErrors { get; init; } = Array.Empty<ValidationError>();

        [JsonIgnore]
        public Exception Exception { get; init; }
    }

    public abstract class ManagerResponse<TStatus, TData> : ManagerResponse<TStatus>
        where TStatus : struct, Enum
    {
        public TData Data { get; init; }
    }
}
