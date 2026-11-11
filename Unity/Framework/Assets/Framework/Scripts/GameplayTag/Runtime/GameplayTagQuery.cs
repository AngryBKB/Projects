using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Assertions;
using Framework.Logger;

namespace Framework.GameplayTags
{
    public enum GameplayTagQueryExprType
    {
        Undefined = 0,
        AnyTagsMatch = 1,
        AllTagsMatch = 2,
        NoTagsMatch = 3,
        AnyExprMatch = 4,
        AllExprMatch = 5,
        NoExprMatch = 6,
    }

    /** Helper class to parse/eval query token streams. */
    public struct QueryEvaluator
    {
        private GameplayTagQuery query;
        private int curStreamIdx;
        private bool readError;

        public static QueryEvaluator Build(GameplayTagQuery query)
        {
            var evaluator = new QueryEvaluator() { query = query, curStreamIdx = 0, readError = false };
            return evaluator;
        }

        /** Evaluates the query against the given tag container and returns the result (true if matching, false otherwise). */
        public bool Eval(GameplayTagContainer tags)
        {
            curStreamIdx = 0;
            if (readError)
            {
                return false;
            }

            var ret = false;

            var hasRootExpression = GetToken();
            if (!readError && hasRootExpression > 0)
            {
                ret = EvalExpr(tags);
            }

            Assert.IsTrue(curStreamIdx == query.queryTokenStream.Count);
            return ret;
        }

        /** Parses the token stream into an Expr. */
        public void Read(out GameplayTagQueryExpression e)
        {
            e = new GameplayTagQueryExpression();
            curStreamIdx = 0;

            if (query.queryTokenStream.Count > 0)
            {
                if (!readError)
                {
                    var hasRootExpression = GetToken();
                    if (!readError && hasRootExpression > 0)
                    {
                        ReadExpr(ref e);
                    }
                }

                Assert.IsTrue(curStreamIdx == query.queryTokenStream.Count);
            }
        }

        private void ReadExpr(ref GameplayTagQueryExpression e)
        {
            e.SetExprType((GameplayTagQueryExprType)GetToken());
            if (readError)
            {
                return;
            }

            if (e.UsesTagSet())
            {
                // parse tag set
                var numTags = GetToken();
                if (readError)
                {
                    return;
                }

                for (var idx = 0; idx < numTags; ++idx)
                {
                    var tagIdx = GetToken();
                    if (readError)
                    {
                        return;
                    }

                    var tag = query.GetTagFromIndex(tagIdx);
                    e.AddTag(tag);
                }
            }
            else if (e.UsesExprSet())
            {
                // parse expr set
                var numExprs = GetToken();
                if (readError)
                {
                    return;
                }

                for (var idx = 0; idx < numExprs; ++idx)
                {
                    var exp = new GameplayTagQueryExpression();
                    ReadExpr(ref exp);
                    e.AddExpr(exp);
                }
            }
        }

        private bool EvalAnyTagsMatch(GameplayTagContainer tags, bool skip)
        {
            var shortCircuit = skip;
            var result = false;

            // parse tagset
            var numTags = GetToken();
            if (readError)
            {
                return false;
            }

            for (var idx = 0; idx < numTags; ++idx)
            {
                var tagIdx = GetToken();
                if (readError)
                {
                    return false;
                }

                if (shortCircuit == false)
                {
                    var tag = query.GetTagFromIndex(tagIdx);
                    var hasTag = tags.HasTag(tag);
                    if (hasTag)
                    {
                        // one match is sufficient for a true result!
                        shortCircuit = true;
                        result = true;
                    }
                }
            }

            return result;
        }

        private bool EvalAllTagsMatch(GameplayTagContainer tags, bool skip)
        {
            var shortCircuit = skip;

            // assume true until proven otherwise
            var result = true;

            // parse tagset
            var numTags = GetToken();
            if (readError)
            {
                return false;
            }

            for (var idx = 0; idx < numTags; ++idx)
            {
                var tagIdx = GetToken();
                if (readError)
                {
                    return false;
                }

                if (shortCircuit == false)
                {
                    var tag = query.GetTagFromIndex(tagIdx);
                    var hasTag = tags.HasTag(tag);
                    if (!hasTag)
                    {
                        // one failed match is sufficient for a false result
                        shortCircuit = true;
                        result = false;
                    }
                }
            }

            return result;
        }

        private bool EvalNoTagsMatch(GameplayTagContainer tags, bool skip)
        {
            var shortCircuit = skip;

            // assume true until proven otherwise
            var result = true;

            // parse tagset
            var numTags = GetToken();
            if (readError)
            {
                return false;
            }

            for (var idx = 0; idx < numTags; ++idx)
            {
                var tagIdx = GetToken();
                if (readError)
                {
                    return false;
                }

                if (!shortCircuit)
                {
                    var tag = query.GetTagFromIndex(tagIdx);
                    var hasTag = tags.HasTag(tag);
                    if (hasTag)
                    {
                        // one match is sufficient for a false result
                        shortCircuit = true;
                        result = false;
                    }
                }
            }

            return result;
        }

        private bool EvalAnyExprMatch(GameplayTagContainer tags, bool skip)
        {
            var shortCircuit = skip;

            // assume false until proven otherwise
            var result = false;

            // parse exprset
            var numExprs = GetToken();
            if (readError)
            {
                return false;
            }

            for (var idx = 0; idx < numExprs; ++idx)
            {
                var exprResult = EvalExpr(tags, shortCircuit);
                if (!shortCircuit && exprResult)
                {
                    // one match is sufficient for true result
                    result = true;
                    shortCircuit = true;
                }
            }

            return result;
        }

        private bool EvalAllExprMatch(GameplayTagContainer tags, bool skip)
        {
            var shortCircuit = skip;

            // assume true until proven otherwise
            var result = true;

            // parse exprset
            var numExprs = GetToken();
            if (readError)
            {
                return false;
            }

            for (var idx = 0; idx < numExprs; ++idx)
            {
                var exprResult = EvalExpr(tags, shortCircuit);
                if (!shortCircuit && !exprResult)
                {
                    // one fail is sufficient for false result
                    result = false;
                    shortCircuit = true;
                }
            }

            return result;
        }

        private bool EvalNoExprMatch(GameplayTagContainer tags, bool skip)
        {
            var shortCircuit = skip;

            // assume true until proven otherwise
            var result = true;

            // parse exprset
            var numExprs = GetToken();
            if (readError)
            {
                return false;
            }

            for (var idx = 0; idx < numExprs; ++idx)
            {
                var exprResult = EvalExpr(tags, shortCircuit);
                if (!shortCircuit && exprResult)
                {
                    // one match is sufficient for fail result
                    result = false;
                    shortCircuit = true;
                }
            }

            return result;
        }

        private bool EvalExpr(GameplayTagContainer tags, bool skip = false)
        {
            var exprType = (GameplayTagQueryExprType)GetToken();
            if (readError)
            {
                return false;
            }

            // emit exprdata
            switch (exprType)
            {
                case GameplayTagQueryExprType.AnyTagsMatch:
                    return EvalAnyTagsMatch(tags, skip);
                case GameplayTagQueryExprType.AllTagsMatch:
                    return EvalAllTagsMatch(tags, skip);
                case GameplayTagQueryExprType.NoTagsMatch:
                    return EvalNoTagsMatch(tags, skip);

                case GameplayTagQueryExprType.AnyExprMatch:
                    return EvalAnyExprMatch(tags, skip);
                case GameplayTagQueryExprType.AllExprMatch:
                    return EvalAllExprMatch(tags, skip);
                case GameplayTagQueryExprType.NoExprMatch:
                    return EvalNoExprMatch(tags, skip);
            }

            Assert.IsTrue(false);
            return false;
        }

        /** Returns the next token in the stream. If there's a read error, sets bReadError and returns zero, so be sure to check that. */
        private ushort GetToken()
        {
            if (curStreamIdx >= 0 && curStreamIdx < query.queryTokenStream.Count)
            {
                return query.queryTokenStream[curStreamIdx++];
            }

            Log.Error("Error parsing GameplayTagQuery!");
            readError = true;
            return 0;
        }
    };

    public struct GameplayTagQueryExpression
    {
        /** Which type of expression this is. */
        public GameplayTagQueryExprType exprType;

        /** Expression list, for expression types that need it */
        public List<GameplayTagQueryExpression> exprSet;

        /** Tag list, for expression types that need it */
        public List<GameplayTag> tagSet;

        public void SetExprType(GameplayTagQueryExprType type)
        {
            exprType = type;
            if (UsesExprSet())
            {
                if (exprSet == null)
                {
                    exprSet = new List<GameplayTagQueryExpression>();
                }
            }
            else if (UsesTagSet())
            {
                if (tagSet == null)
                {
                    tagSet = new List<GameplayTag>();
                }
            }
        }

        public void Clear()
        {
            exprType = GameplayTagQueryExprType.Undefined;
            if (exprSet != null)
            {
                exprSet.Clear();
            }

            if (tagSet != null)
            {
                tagSet.Clear();
            }
        }

        public static GameplayTagQueryExpression CreateForPool(int capacity)
        {
            var expression = new GameplayTagQueryExpression();
            expression.exprSet = new List<GameplayTagQueryExpression>(capacity);
            expression.tagSet = new List<GameplayTag>(capacity);
            
            return expression;
        }

        /** 
	 * Fluid syntax approach for setting the type of this expression. 
	 */
        public static GameplayTagQueryExpression MakeExpression_AnyTagsMatch()
        {
            var expression = new GameplayTagQueryExpression
            {
                exprType = GameplayTagQueryExprType.AnyTagsMatch,
                tagSet = new List<GameplayTag>()
            };

            return expression;
        }

        public static GameplayTagQueryExpression MakeExpression_AllTagsMatch()
        {
            var expression = new GameplayTagQueryExpression
            {
                exprType = GameplayTagQueryExprType.AllTagsMatch,
                tagSet = new List<GameplayTag>()
            };

            return expression;
        }

        public static GameplayTagQueryExpression MakeExpression_NoTagsMatch()
        {
            var expression = new GameplayTagQueryExpression
            {
                exprType = GameplayTagQueryExprType.NoTagsMatch,
                tagSet = new List<GameplayTag>()
            };

            return expression;
        }

        public static GameplayTagQueryExpression MakeExpression_AnyExprMatch()
        {
            var expression = new GameplayTagQueryExpression
            {
                exprType = GameplayTagQueryExprType.AnyExprMatch,
                exprSet = new List<GameplayTagQueryExpression>(),
            };

            return expression;
        }

        public static GameplayTagQueryExpression MakeExpression_AllExprMatch()
        {
            var expression = new GameplayTagQueryExpression
            {
                exprType = GameplayTagQueryExprType.AllExprMatch,
                exprSet = new List<GameplayTagQueryExpression>(),
            };

            return expression;
        }

        public static GameplayTagQueryExpression MakeExpression_NoExprMatch()
        {
            var expression = new GameplayTagQueryExpression
            {
                exprType = GameplayTagQueryExprType.NoExprMatch,
                exprSet = new List<GameplayTagQueryExpression>(),
            };

            return expression;
        }
        
        public void AnyTagsMatch()
        {
            exprType = GameplayTagQueryExprType.AnyTagsMatch;
            if (tagSet == null)
            {
                tagSet = new List<GameplayTag>();
            }
            else
            {
                tagSet.Clear();
            }

            if (exprSet != null)
            {
                exprSet.Clear();
            }
        }

        public void AllTagsMatch()
        {
            exprType = GameplayTagQueryExprType.AllTagsMatch;
            if (tagSet == null)
            {
                tagSet = new List<GameplayTag>();
            }
            else
            {
                tagSet.Clear();
            }

            if (exprSet != null)
            {
                exprSet.Clear();
            }
        }

        public void NoTagsMatch()
        {
            exprType = GameplayTagQueryExprType.NoTagsMatch;
            if (tagSet == null)
            {
                tagSet = new List<GameplayTag>();
            }
            else
            {
                tagSet.Clear();
            }

            if (exprSet != null)
            {
                exprSet.Clear();
            }
        }

        public void AnyExprMatch()
        {
            exprType = GameplayTagQueryExprType.AnyExprMatch;
            if (tagSet != null)
            {
                tagSet.Clear();
            }
            
            if (exprSet == null)
            {
                exprSet = new List<GameplayTagQueryExpression>();
            }
            else
            {
                exprSet.Clear();
            }
        }

        public void AllExprMatch()
        {
            exprType = GameplayTagQueryExprType.AllExprMatch;
            if (tagSet != null)
            {
                tagSet.Clear();
            }
            
            if (exprSet == null)
            {
                exprSet = new List<GameplayTagQueryExpression>();
            }
            else
            {
                exprSet.Clear();
            }
        }

        public void NoExprMatch()
        {
            exprType = GameplayTagQueryExprType.NoExprMatch;
            if (tagSet != null)
            {
                tagSet.Clear();
            }
            
            if (exprSet == null)
            {
                exprSet = new List<GameplayTagQueryExpression>();
            }
            else
            {
                exprSet.Clear();
            }
        }

        public GameplayTagQueryExpression AddTag(string tagName)
        {
            Assert.IsTrue(UsesTagSet());
            var tag = GameplayTagsManager.Instance.RequestGameplayTag(tagName);
            return AddTag(tag);
        }

        public GameplayTagQueryExpression AddTag(GameplayTag tag)
        {
            Assert.IsTrue(UsesTagSet());
            tagSet.Add(tag);
            return this;
        }

        public GameplayTagQueryExpression AddTags(GameplayTagContainer tags)
        {
            Assert.IsTrue(UsesTagSet());
            var ts = tags.GetGameplayTags();
            if (ts != null)
            {
                tagSet.AddRange(ts);
            }
            return this;
        }

        public GameplayTagQueryExpression AddExpr(GameplayTagQueryExpression expr)
        {
            Assert.IsTrue(UsesExprSet());
            exprSet.Add(expr);
            return this;
        }

        /** Writes this expression to the given token stream. */
        public void EmitTokens(List<ushort> tokenStream, List<GameplayTag> tgDictionary)
        {
            // emit exprtype
            tokenStream.Add((ushort)exprType);

            // emit exprdata
            switch (exprType)
            {
                case GameplayTagQueryExprType.AnyTagsMatch:
                case GameplayTagQueryExprType.AllTagsMatch:
                case GameplayTagQueryExprType.NoTagsMatch:
                {
                    // emit tagset
                    var numTags = (ushort)tagSet.Count;
                    tokenStream.Add(numTags);

                    foreach (var tag in tagSet)
                    {
                        tgDictionary.AddUnique(tag, out var index);
                        var tagIdx = (ushort)index;
                        Assert.IsTrue(tagIdx <= 254); // we reserve token 255 for internal use, so 254 is max unique tags
                        tokenStream.Add(tagIdx);
                    }
                }
                    break;

                case GameplayTagQueryExprType.AnyExprMatch:
                case GameplayTagQueryExprType.AllExprMatch:
                case GameplayTagQueryExprType.NoExprMatch:
                {
                    // emit tagset
                    var numExprs = (ushort)exprSet.Count;
                    tokenStream.Add(numExprs);

                    foreach (var e in exprSet)
                    {
                        e.EmitTokens(tokenStream, tgDictionary);
                    }
                }
                    break;
            }
        }

        /** Returns true if this expression uses the tag data. */
        [MethodImpl((MethodImplOptions)256)]
        public bool UsesTagSet()
        {
            return exprType.IsTagType();
        }

        /** Returns true if this expression uses the expression list data. */
        [MethodImpl((MethodImplOptions)256)]
        public bool UsesExprSet()
        {
            return exprType.IsExprType();
        }
    }
    
    ///  <summary>
    /// An FGameplayTagQuery is a logical query that can be run against an GameplayTagContainer.  A query that succeeds is said to "match".
    /// Queries are logical expressions that can test the intersection properties of another tag container (all, any, or none), or the matching state of a set of sub-expressions
    /// (all, any, or none). This allows queries to be arbitrarily recursive and very expressive.  For instance, if you wanted to test if a given tag container contained tags
    /// ((A &amp;&amp; B) || (C)) &amp;&amp; (!D), you would construct your query in the form ALL( ANY( ALL(A,B), ALL(C) ), NONE(D) )
    ///
    /// You can expose the query structs to Blueprints and edit them with a custom editor, or you can construct them natively in code.
    ///
    /// Example of how to build a query via code:
    ///	GameplayTagQuery Q;
    ///	Q.BuildQuery(
    ///		GameplayTagQueryExpression()
    /// 		.AllTagsMatch()
    ///		.AddTag(GameplayTag::RequestGameplayTag(("Animal.Mammal.Dog.Corgi"))
    ///		.AddTag(GameplayTag::RequestGameplayTag("Plant.Tree.Spruce"))
    ///		);
    ///
    /// Queries are internally represented as a byte stream that is memory-efficient and can be evaluated quickly at runtime.
    /// Note: these have an extensive details and graph pin customization for editing, so there is no need to expose the internals to Blueprints.
    ///  </summary>
    [Serializable]
    public struct GameplayTagQuery
    {
        /** List of tags referenced by this entire query. Token stream stored indices into this list. */
        public List<GameplayTag> tagDictionary;

        /** Stream representation of the actual hierarchical query */
        public List<ushort> queryTokenStream;

        private static readonly GameplayTagQuery emptyQuery = new GameplayTagQuery();

        public static GameplayTagQuery empty
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return emptyQuery;
            }
        }

        public static GameplayTagQuery CreateForPool(int capacity = 32)
        {
            var query = new GameplayTagQuery();

            query.tagDictionary = new List<GameplayTag>(capacity);
            query.queryTokenStream = new List<ushort>(capacity);

            return query;
        }

        [MethodImpl((MethodImplOptions)256)]
        public static GameplayTagQuery MakeQuery_MatchAnyTags(GameplayTagContainer tags)
        {
            return BuildQuery(GameplayTagQueryExpression.MakeExpression_AnyTagsMatch().AddTags(tags));
        }

        [MethodImpl((MethodImplOptions)256)]
        public static GameplayTagQuery MakeQuery_MatchAllTags(GameplayTagContainer tags)
        {
            return BuildQuery(GameplayTagQueryExpression.MakeExpression_AllTagsMatch().AddTags(tags));
        }

        [MethodImpl((MethodImplOptions)256)]
        public static GameplayTagQuery MakeQuery_MatchNoTags(GameplayTagContainer tags)
        {
            return BuildQuery(GameplayTagQueryExpression.MakeExpression_NoTagsMatch().AddTags(tags));
        }

        [MethodImpl((MethodImplOptions)256)]
        public static GameplayTagQuery MakeQuery_MatchTag(GameplayTag tag)
        {
            return BuildQuery(GameplayTagQueryExpression.MakeExpression_AllTagsMatch().AddTag(tag));
        }

        /** Returns a gameplay tag from the tag dictionary */
        public GameplayTag GetTagFromIndex(int tagIdx)
        {
            Assert.IsTrue(tagIdx >= 0 && tagIdx < tagDictionary.Count);
            return tagDictionary[tagIdx];
        }

        public void ReplaceTagsFast(GameplayTagContainer tags)
        {
            Assert.IsTrue(tags.Count == tagDictionary.Count);
            tagDictionary.Clear();
            var ts = tags.GetGameplayTags();
            if (ts != null)
            {
                tagDictionary.AddRange(ts);
            }
        }

        /** Replaces existing tags with passed in tag. Does not modify the tag query expression logic. Useful when you need to cache off and update often used query. */
        public void ReplaceTagFast(GameplayTag tag)
        {
            Assert.IsTrue(1 == tagDictionary.Count);
            tagDictionary.Clear();
            tagDictionary.Add(tag);
        }

        /** Returns true if the given tags match this query, or false otherwise. */
        public readonly bool Matches(GameplayTagContainer tags)
        {
            var evaluator = QueryEvaluator.Build(this);
            return evaluator.Eval(tags);
        }

        /** Returns true if this query is empty, false otherwise. */
        public bool IsEmpty
        {
            get { return queryTokenStream == null || queryTokenStream.Count == 0 || queryTokenStream[0] <= 0; }
        }

        /** Resets this query to its default empty state. */
        public void Clear()
        {
            if (tagDictionary != null)
            {
                tagDictionary.Clear();
            }

            if (queryTokenStream != null)
            {
                queryTokenStream.Clear();
            }
        }

        /** Static function to assemble and return a query. */
        public static GameplayTagQuery BuildQuery(GameplayTagQueryExpression rootQueryExpr)
        {
            if (rootQueryExpr.exprType == GameplayTagQueryExprType.Undefined)
            {
                return empty;
            }            
            
            var tagQuery = new GameplayTagQuery();
            tagQuery.Build(rootQueryExpr);
            return tagQuery;
        }

        public void Build(GameplayTagQueryExpression rootQueryExpr)
        {
            if (rootQueryExpr.exprType == GameplayTagQueryExprType.Undefined)
            {
                if (tagDictionary != null)
                {
                    tagDictionary.Clear();
                }

                if (queryTokenStream != null)
                {
                    queryTokenStream.Clear();
                }
            }
            else
            {
                // Reserve size here is arbitrary, goal is to minimizing reallocs while being respectful of mem usage
                if (tagDictionary == null)
                {
                    tagDictionary = new List<GameplayTag>(32);
                }
                else
                {
                    tagDictionary.Clear();
                }

                if (queryTokenStream == null)
                {
                    queryTokenStream = new List<ushort>(32);
                }
                else
                {
                    queryTokenStream.Clear();
                }
                
                // emit the query
                queryTokenStream.Add(1); // true to indicate is has a root expression
                rootQueryExpr.EmitTokens(queryTokenStream, tagDictionary);
            }
        }

        /** Builds a GameplayTagQueryExpression from this query. */
        public readonly void GetQueryExpr(out GameplayTagQueryExpression outExpr)
        {
            // build the FExpr tree from the token stream and return it
            var evaluator = QueryEvaluator.Build(this);
            evaluator.Read(out outExpr);
        }
    }
}