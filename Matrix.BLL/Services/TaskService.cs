using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Matrix.DAL.Entities;
using Matrix.DAL.Enums;
using Matrix.DAL.Repositories.Interfaces.Base;
using Matrix.DAL.Repositories.Options;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;

namespace Matrix.BLL.Services;

public class TaskExecutorService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IServer _server;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

    public TaskExecutorService(IServiceScopeFactory scopeFactory, IServer server)
    {
        _scopeFactory = scopeFactory;
        _server = server;
    }
    
    private string GetServerAddress()
    {
        var addresses = _server.Features.Get<IServerAddressesFeature>()?.Addresses;

        if (addresses == null || addresses.Count == 0)
            return "unknown";
        
        return addresses.First();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var repo = scope.ServiceProvider.GetRequiredService<IRepositoryWrapper>();

                await ProcessNextAsync(repo, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch
            {
                // ігноруємо помилки у циклі
            }

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }

    private async Task ProcessNextAsync(IRepositoryWrapper repo, CancellationToken cancellationToken)
    {
        var taskRecord = await repo.TaskRecordsRepository.GetFirstOrDefaultAsync(new QueryOptions<TaskRecord>
        {
            Filter = task => task.Status == Status.Queued,
        });

        if (taskRecord == null)
            return;

        try
        {
            taskRecord.Status = Status.Running;
            taskRecord.PortName = GetServerAddress();
            taskRecord.Progress = 0.0;
            repo.TaskRecordsRepository.Update(taskRecord);
            await repo.SaveChangesAsync();

            var coefficients = DeserializeMatrix(taskRecord.CoefficientsJson);
            var constants = DeserializeMatrix(taskRecord.ConstantsJson);
            ValidateDimensions(coefficients, constants);

            await SimulateWorkAsync(5_000, cancellationToken);
            taskRecord.Progress = 20;
            await UpdateProgressAsync(repo, taskRecord);

            HeavyMatrixPreprocessing(coefficients, cancellationToken);
            await SimulateWorkAsync(5_000, cancellationToken);
            taskRecord.Progress = 40;
            await UpdateProgressAsync(repo, taskRecord);

            var solution = MultiplyMatrixByMatrix(coefficients, constants);
            await SimulateWorkAsync(2_000, cancellationToken);
            taskRecord.Progress = 60;
            await UpdateProgressAsync(repo, taskRecord);

            await SimulateWorkAsync(2_000, cancellationToken);
            taskRecord.Progress = 80;
            await UpdateProgressAsync(repo, taskRecord);

            taskRecord.ResultJson = JsonSerializer.Serialize(solution, _jsonOptions);
            taskRecord.Progress = 100;
            taskRecord.Status = Status.Completed;
            taskRecord.CompletedAt = DateTime.UtcNow;

            repo.TaskRecordsRepository.Update(taskRecord);
            await repo.SaveChangesAsync();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // завдання скасовано
        }
        catch
        {
            try
            {
                taskRecord.Status = Status.Failed;
                taskRecord.Progress = Math.Min(taskRecord.Progress, 100);
                repo.TaskRecordsRepository.Update(taskRecord);
                await repo.SaveChangesAsync();
            }
            catch
            {
                // ігноруємо помилки при збереженні
            }
        }
    }

    private async Task UpdateProgressAsync(IRepositoryWrapper repo, TaskRecord record)
    {
        repo.TaskRecordsRepository.Update(record);
        await repo.SaveChangesAsync();
    }

    private async Task SimulateWorkAsync(int milliseconds, CancellationToken token)
    {
        var start = DateTime.UtcNow;
        while ((DateTime.UtcNow - start).TotalMilliseconds < milliseconds)
        {
            for (int i = 0; i < 50_000; i++)
            {
                double dummy = Math.Sqrt(i) * (i % 2 == 0 ? 1.0 : -1.0);
                _ = dummy;
                if (i % 1000 == 0)
                    token.ThrowIfCancellationRequested();
            }

            await Task.Yield();
            token.ThrowIfCancellationRequested();
        }
    }

    private void HeavyMatrixPreprocessing(double[][] matrix, CancellationToken token)
    {
        if (matrix == null) return;

        int rows = matrix.Length;
        int cols = matrix[0].Length;

        for (int i = 0; i < rows; i++)
        {
            var row = matrix[i];
            if (row == null) continue;

            for (int j = 0; j < cols; j++)
            {
                double val = row[j];
                double acc = 0;
                for (int k = 0; k < 200; k++)
                {
                    acc += Math.Pow(Math.Abs(Math.Sin(val + k)), 0.5);
                    if ((k & 31) == 0)
                        token.ThrowIfCancellationRequested();
                }
            }
        }
    }

    private double[][] DeserializeMatrix(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            throw new ArgumentException("Matrix JSON is empty");

        var mat = JsonSerializer.Deserialize<double[][]>(json, _jsonOptions);
        if (mat == null || mat.Length == 0)
            throw new ArgumentException("Matrix deserialization failed or empty");

        for (int i = 0; i < mat.Length; i++)
            if (mat[i] == null || mat[i].Length == 0)
                throw new ArgumentException($"Row {i} of matrix is null or empty");

        return mat;
    }

    private void ValidateDimensions(double[][] a, double[][] b)
    {
        if (a == null || b == null)
            throw new ArgumentNullException("Matrices cannot be null");

        int aCols = a[0].Length;
        for (int i = 1; i < a.Length; i++)
            if (a[i].Length != aCols)
                throw new ArgumentException("All rows in the first matrix must have the same number of columns.");

        int bRows = b.Length;
        int bCols = b[0].Length;
        for (int i = 1; i < b.Length; i++)
            if (b[i].Length != bCols)
                throw new ArgumentException("All rows in the second matrix must have the same number of columns.");

        if (aCols != bRows)
            throw new ArgumentException($"Matrix multiplication invalid: first matrix cols ({aCols}) != second matrix rows ({bRows}).");
    }

    private double[][] MultiplyMatrixByMatrix(double[][] a, double[][] b)
    {
        int m = a.Length;
        int n = a[0].Length;
        int p = b[0].Length;

        var result = new double[m][];
        for (int i = 0; i < m; i++)
            result[i] = new double[p];

        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < p; j++)
            {
                double sum = 0.0;
                for (int k = 0; k < n; k++)
                    sum += a[i][k] * b[k][j];
                result[i][j] = sum;
            }
        }

        return result;
    }
}
