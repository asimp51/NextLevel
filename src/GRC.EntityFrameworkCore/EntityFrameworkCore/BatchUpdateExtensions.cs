using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq.Expressions;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Z.EntityFramework.Extensions;

namespace GRC.EntityFrameworkCore
{
    public static class BatchUpdateExtensions
    {
        //
        // Summary:
        //     An IQueryable<T> extension method that updates all rows from the query using
        //     an expression without retrieving entities.
        //
        // Parameters:
        //   query:
        //     The query to update rows from without retrieving entities.
        //
        //   updateFactory:
        //     The update expression.
        //
        // Type parameters:
        //   T:
        //     The type of elements of the query.
        //
        // Returns:
        //     The number of rows affected.
        public static int Update<T>(this IQueryable<T> query, Expression<Func<T, T>> updateFactory) where T : class
        {
            return query.Update(updateFactory, null);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates all rows from the query using
        //     an expression without retrieving entities.
        //
        // Parameters:
        //   query:
        //     The query to update rows from without retrieving entities.
        //
        //   updateFactory:
        //     The update expression.
        //
        //   batchUpdateBuilder:
        //     The batch builder action to change default configuration.
        //
        // Type parameters:
        //   T:
        //     The type of elements of the query.
        //
        // Returns:
        //     The number of rows affected.
        public static int Update<T>(this IQueryable<T> query, Expression<Func<T, T>> updateFactory, Action<BatchUpdate> batchUpdateBuilder) where T : class
        {
            return query.UpdateFromQuery(updateFactory, batchUpdateBuilder);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates from query.
        //
        // Parameters:
        //   query:
        //     The query to act on.
        //
        //   expandoObject:
        //     The expandoObject.
        //
        // Type parameters:
        //   T:
        //     Type of the entity.
        //
        // Returns:
        //     The number of row affected.
        public static int Update<T>(this IQueryable<T> query, ExpandoObject expandoObject) where T : class
        {
            return query.Update((IDictionary<string, object>)expandoObject, (Action<BatchUpdate>)null);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates from query.
        //
        // Parameters:
        //   query:
        //     The query to act on.
        //
        //   expandoObject:
        //     The expandoObject.
        //
        //   batchUpdateBuilder:
        //     The batch builder action to change default configuration.
        //
        // Type parameters:
        //   T:
        //     Type of the entity.
        //
        // Returns:
        //     The number of row affected.
        public static int Update<T>(this IQueryable<T> query, ExpandoObject expandoObject, Action<BatchUpdate> batchUpdateBuilder) where T : class
        {
            return query.Update((IDictionary<string, object>)expandoObject, batchUpdateBuilder);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates from query.
        //
        // Parameters:
        //   query:
        //     The query to act on.
        //
        //   dictionary:
        //     The dictionary.
        //
        // Type parameters:
        //   T:
        //     Type of the entity.
        //
        // Returns:
        //     The number of row affected.
        public static int Update<T>(this IQueryable<T> query, IDictionary<string, object> dictionary) where T : class
        {
            return query.Update(dictionary, null);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates from query.
        //
        // Parameters:
        //   query:
        //     The query to act on.
        //
        //   dictionary:
        //     The dictionary.
        //
        //   batchUpdateBuilder:
        //     The batch builder action to change default configuration.
        //
        // Type parameters:
        //   T:
        //     Type of the entity.
        //
        // Returns:
        //     The number of row affected.
        public static int Update<T>(this IQueryable<T> query, IDictionary<string, object> dictionary, Action<BatchUpdate> batchUpdateBuilder) where T : class
        {
            return query.UpdateFromQuery(dictionary, batchUpdateBuilder);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates from query.
        //
        // Parameters:
        //   query:
        //     The query to act on.
        //
        //   batchUpdateBuilder:
        //     The batch builder action to change default configuration.
        //
        // Type parameters:
        //   T:
        //     Type of the entity.
        //
        // Returns:
        //     The number of row affected.
        public static int Update<T>(this IQueryable<T> query, Expression<Func<T, object>> updateExpression) where T : class
        {
            return query.Update(updateExpression, null);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates from query.
        //
        // Parameters:
        //   query:
        //     The query to act on.
        //
        //   updateExpression:
        //     The update expression.
        //
        //   batchUpdateBuilder:
        //     The batch builder action to change default configuration.
        //
        // Type parameters:
        //   T:
        //     Type of the entity.
        //
        // Returns:
        //     The number of row affected.
        public static int Update<T>(this IQueryable<T> query, Expression<Func<T, object>> updateExpression, Action<BatchUpdate> batchUpdateBuilder) where T : class
        {
            return query.UpdateFromQuery(updateExpression, batchUpdateBuilder);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates all rows asynchronously from the
        //     query using an expression without retrieving entities.
        //
        // Parameters:
        //   query:
        //     The query to update rows from without retrieving entities.
        //
        //   updateFactory:
        //     The update factory.
        //
        //   cancellationToken:
        //     The cancellation token.
        //
        // Type parameters:
        //   T:
        //     The type of elements of the query.
        //
        // Returns:
        //     A task with the number of rows affected.
        public static Task<int> UpdateAsync<T>(this IQueryable<T> query, Expression<Func<T, T>> updateFactory, CancellationToken cancellationToken = default(CancellationToken)) where T : class
        {
            return Task.Run(() => query.Update(updateFactory, null), cancellationToken);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates all rows from the query using
        //     an expression without retrieving entities.
        //
        // Parameters:
        //   query:
        //     The query to update rows from without retrieving entities.
        //
        //   updateFactory:
        //     The update factory.
        //
        //   batchUpdateBuilder:
        //     The batch update builder to change default configuration.
        //
        //   cancellationToken:
        //     The cancellation token.
        //
        // Type parameters:
        //   T:
        //     The type of elements of the query.
        //
        // Returns:
        //     A task with the number of rows affected.
        public static Task<int> UpdateAsync<T>(this IQueryable<T> query, Expression<Func<T, T>> updateFactory, Action<BatchUpdate> batchUpdateBuilder, CancellationToken cancellationToken = default(CancellationToken)) where T : class
        {
            return Task.Run(() => query.Update(updateFactory, batchUpdateBuilder), cancellationToken);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates all rows asynchronously from the
        //     query using an expression without retrieving entities.
        //
        // Parameters:
        //   query:
        //     The query to update rows from without retrieving entities.
        //
        //   expandoObject:
        //     The expandoObject.
        //
        // Type parameters:
        //   T:
        //     The type of elements of the query.
        //
        // Returns:
        //     A Task.
        public static async Task<int> UpdateAsync<T>(this IQueryable<T> query, ExpandoObject expandoObject) where T : class
        {
            return await Task.Run(() => query.Update(expandoObject)).ConfigureAwait(continueOnCapturedContext: false);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates all rows asynchronously from the
        //     query using an expression without retrieving entities.
        //
        // Parameters:
        //   query:
        //     The query to update rows from without retrieving entities.
        //
        //   expandoObject:
        //     The expandoObject.
        //
        //   cancellationToken:
        //     The cancellation token.
        //
        // Type parameters:
        //   T:
        //     The type of elements of the query.
        //
        // Returns:
        //     A Task.
        public static async Task<int> UpdateAsync<T>(this IQueryable<T> query, ExpandoObject expandoObject, CancellationToken cancellationToken) where T : class
        {
            return await Task.Run(() => query.Update(expandoObject), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates all rows asynchronously from the
        //     query using an expression without retrieving entities.
        //
        // Parameters:
        //   query:
        //     The query to update rows from without retrieving entities.
        //
        //   expandoObject:
        //     The expandoObject.
        //
        //   batchUpdateBuilder:
        //     The batch update builder to change default configuration.
        //
        // Type parameters:
        //   T:
        //     The type of elements of the query.
        //
        // Returns:
        //     A Task.
        public static async Task<int> UpdateAsync<T>(this IQueryable<T> query, ExpandoObject expandoObject, Action<BatchUpdate> batchUpdateBuilder) where T : class
        {
            return await Task.Run(() => query.Update(expandoObject, batchUpdateBuilder)).ConfigureAwait(continueOnCapturedContext: false);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates all rows asynchronously from the
        //     query using an expression without retrieving entities.
        //
        // Parameters:
        //   query:
        //     The query to update rows from without retrieving entities.
        //
        //   expandoObject:
        //     The expandoObject.
        //
        //   batchUpdateBuilder:
        //     The batch update builder to change default configuration.
        //
        //   cancellationToken:
        //     The cancellation token.
        //
        // Type parameters:
        //   T:
        //     The type of elements of the query.
        //
        // Returns:
        //     A Task.
        public static async Task<int> UpdateAsync<T>(this IQueryable<T> query, ExpandoObject expandoObject, Action<BatchUpdate> batchUpdateBuilder, CancellationToken cancellationToken) where T : class
        {
            return await Task.Run(() => query.Update(expandoObject, batchUpdateBuilder), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates all rows asynchronously from the
        //     query using an expression without retrieving entities.
        //
        // Parameters:
        //   query:
        //     The query to update rows from without retrieving entities.
        //
        //   dictionary:
        //     The dictionary.
        //
        // Type parameters:
        //   T:
        //     The type of elements of the query.
        //
        // Returns:
        //     A Task.
        public static async Task<int> UpdateAsync<T>(this IQueryable<T> query, IDictionary<string, object> dictionary) where T : class
        {
            return await Task.Run(() => query.Update(dictionary)).ConfigureAwait(continueOnCapturedContext: false);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates all rows asynchronously from the
        //     query using an expression without retrieving entities.
        //
        // Parameters:
        //   query:
        //     The query to update rows from without retrieving entities.
        //
        //   dictionary:
        //     The dictionary.
        //
        //   cancellationToken:
        //     The cancellation token.
        //
        // Type parameters:
        //   T:
        //     The type of elements of the query.
        //
        // Returns:
        //     A Task.
        public static async Task<int> UpdateAsync<T>(this IQueryable<T> query, IDictionary<string, object> dictionary, CancellationToken cancellationToken) where T : class
        {
            return await Task.Run(() => query.Update(dictionary), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates all rows asynchronously from the
        //     query using an expression without retrieving entities.
        //
        // Parameters:
        //   query:
        //     The query to update rows from without retrieving entities.
        //
        //   dictionary:
        //     The dictionary.
        //
        //   batchUpdateBuilder:
        //     The batch update builder to change default configuration.
        //
        // Type parameters:
        //   T:
        //     The type of elements of the query.
        //
        // Returns:
        //     A Task.
        public static async Task<int> UpdateAsync<T>(this IQueryable<T> query, IDictionary<string, object> dictionary, Action<BatchUpdate> batchUpdateBuilder) where T : class
        {
            return await Task.Run(() => query.Update(dictionary, batchUpdateBuilder)).ConfigureAwait(continueOnCapturedContext: false);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates all rows asynchronously from the
        //     query using an expression without retrieving entities.
        //
        // Parameters:
        //   query:
        //     The query to update rows from without retrieving entities.
        //
        //   dictionary:
        //     The dictionary.
        //
        //   batchUpdateBuilder:
        //     The batch update builder to change default configuration.
        //
        //   cancellationToken:
        //     The cancellation token.
        //
        // Type parameters:
        //   T:
        //     The type of elements of the query.
        //
        // Returns:
        //     A Task.
        public static async Task<int> UpdateAsync<T>(this IQueryable<T> query, IDictionary<string, object> dictionary, Action<BatchUpdate> batchUpdateBuilder, CancellationToken cancellationToken) where T : class
        {
            return await Task.Run(() => query.Update(dictionary, batchUpdateBuilder), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates from query.
        //
        // Parameters:
        //   query:
        //     The query to act on.
        //
        //   updateExpression:
        //     The update expression.
        //
        // Type parameters:
        //   T:
        //     Type of the entity.
        //
        // Returns:
        //     The number of row affected.
        public static async Task<int> UpdateAsync<T>(this IQueryable<T> query, Expression<Func<T, object>> updateExpression) where T : class
        {
            return await Task.Run(() => query.Update(updateExpression)).ConfigureAwait(continueOnCapturedContext: false);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates from query.
        //
        // Parameters:
        //   query:
        //     The query to act on.
        //
        //   updateExpression:
        //     The update expression.
        //
        //   cancellationToken:
        //     The cancellation token.
        //
        // Type parameters:
        //   T:
        //     Type of the entity.
        //
        // Returns:
        //     The number of row affected.
        public static async Task<int> UpdateAsync<T>(this IQueryable<T> query, Expression<Func<T, object>> updateExpression, CancellationToken cancellationToken) where T : class
        {
            return await Task.Run(() => query.Update(updateExpression), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates from query.
        //
        // Parameters:
        //   query:
        //     The query to act on.
        //
        //   updateExpression:
        //     The update expression.
        //
        //   batchUpdateBuilder:
        //     The batch update builder to change default configuration.
        //
        // Type parameters:
        //   T:
        //     Type of the entity.
        //
        // Returns:
        //     The number of row affected.
        public static async Task<int> UpdateAsync<T>(this IQueryable<T> query, Expression<Func<T, object>> updateExpression, Action<BatchUpdate> batchUpdateBuilder) where T : class
        {
            return await Task.Run(() => query.Update(updateExpression, batchUpdateBuilder)).ConfigureAwait(continueOnCapturedContext: false);
        }

        //
        // Summary:
        //     An IQueryable<T> extension method that updates from query.
        //
        // Parameters:
        //   query:
        //     The query to act on.
        //
        //   updateExpression:
        //     The update expression.
        //
        //   batchUpdateBuilder:
        //     The batch update builder to change default configuration.
        //
        //   cancellationToken:
        //     The cancellation token.
        //
        // Type parameters:
        //   T:
        //     Type of the entity.
        //
        // Returns:
        //     The number of row affected.
        public static async Task<int> UpdateAsync<T>(this IQueryable<T> query, Expression<Func<T, object>> updateExpression, Action<BatchUpdate> batchUpdateBuilder, CancellationToken cancellationToken) where T : class
        {
            return await Task.Run(() => query.Update(updateExpression, batchUpdateBuilder), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
        }
    }
}
