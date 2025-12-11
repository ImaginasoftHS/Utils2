using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Linq.Expressions;
using System.Data.Objects;

namespace ImaginaSoft.Utils.LinqExtentions
{
    public static class LinqExtentions
    {
        public static IEnumerable<TValue> DistinctOn<TValue, TKey>(this IEnumerable<TValue> sequence, Func<TValue, TKey> keySelector)
        {
            if (sequence == null) throw new ArgumentNullException("sequence");
            if (keySelector == null) throw new ArgumentNullException("keySelector");

            return DistinctOnImpl(sequence, keySelector);
        }

        private static IEnumerable<TValue> DistinctOnImpl<TValue, TKey>(IEnumerable<TValue> sequence, Func<TValue, TKey> keySelector)
        {
            var keys = new HashSet<TKey>();

            foreach (TValue value in sequence)
            {
                if (keys.Add(keySelector(value)))
                {
                    yield return value;
                }
            }
        }


        //Linq EF
        /// <summary>
        /// Adds an equivalent SQL WHERE IN() clause to the query, restricting results to a given range
        /// </summary>
        /// <typeparam name="TEntity">Type of entity to query</typeparam>
        /// <typeparam name="TValue">Type of value to query against</typeparam>
        /// <param name="query">Existing query</param>
        /// <param name="selector">Expression to retrieve query field</param>
        /// <param name="collection">Collection of values to limit query</param>
        /// <returns>Query with added WHERE IN() clause</returns>
        public static IQueryable<TEntity> WhereIn<TEntity, TValue>
        (
            this ObjectQuery<TEntity> query,
            Expression<Func<TEntity, TValue>> selector,
            IEnumerable<TValue> collection
        )
        {
            ParameterExpression p = selector.Parameters.Single();

            //if there are no elements to the WHERE clause,
            //we want no matches:
            if (!collection.Any()) return query.Where(x => false);

            if (collection.Count() > 3000) //could move this value to config
                throw new ArgumentException("Collection too large - execution will cause stack overflow", "collection");

            IEnumerable<Expression> equals = collection.Select(value =>
               (Expression)Expression.Equal(selector.Body,
                    Expression.Constant(value, typeof(TValue))));

            Expression body = equals.Aggregate((accumulate, equal) =>
                Expression.Or(accumulate, equal));

            return query.Where(Expression.Lambda<Func<TEntity, bool>>(body, p));
        }



        private static Expression<Func<TElement, bool>> BuildContainsExpression<TElement, TValue>(
    Expression<Func<TElement, TValue>> valueSelector, IEnumerable<TValue> values)
        {
            if (null == valueSelector)
            {
                throw new ArgumentNullException("valueSelector");
            }
            if (null == values)
            {
                throw new ArgumentNullException("values");
            }
            ParameterExpression p = valueSelector.Parameters.Single();
            TValue[] enumerable = values as TValue[] ?? values.ToArray();
            if (!enumerable.Any())
            {
                return e => false;
            }
            IEnumerable<Expression> equals =
                enumerable.Select(
                    value =>
                    (Expression)Expression.Equal(valueSelector.Body, Expression.Constant(value, typeof(TValue))));
            Expression body = equals.Aggregate(Expression.Or);
            return Expression.Lambda<Func<TElement, bool>>(body, p);
        }
    }
}
