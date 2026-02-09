using App.Dtos;
using App.Services;
using Serilog;
using Serilog.Configuration;
using Serilog.Core;
using Serilog.Events;

namespace App.Logging;

public interface IMemoryCacheSink : ILogEventSink
{
}
