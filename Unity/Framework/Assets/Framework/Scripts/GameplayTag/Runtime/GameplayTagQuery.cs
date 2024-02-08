using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Assertions;

namespace Framework.GameplayTags
{
    /**
 * An FGameplayTagQuery is a logical query that can be run against an GameplayTagContainer.  A query that succeeds is said to "match".
 * Queries are logical expressions that can test the intersection properties of another tag container (all, any, or none), or the matching state of a set of sub-expressions
 * (all, any, or none). This allows queries to be arbitrarily recursive and very expressive.  For instance, if you wanted to test if a given tag container contained tags 
 * ((A && B) || (C)) && (!D), you would construct your query in the form ALL( ANY( ALL(A,B), ALL(C) ), NONE(D) )
 * 
 * You can expose the query structs to Blueprints and edit them with a custom editor, or you can construct them natively in code. 
 * 
 * Example of how to build a query via code:
 *	GameplayTagQuery Q;
 *	Q.BuildQuery(
 *		GameplayTagQueryExpression()
 * 		.AllTagsMatch()
 *		.AddTag(GameplayTag::RequestGameplayTag(("Animal.Mammal.Dog.Corgi"))
 *		.AddTag(GameplayTag::RequestGameplayTag("Plant.Tree.Spruce"))
 *		);
 * 
 * Queries are internally represented as a byte stream that is memory-efficient and can be evaluated quickly at runtime.
 * Note: these have an extensive details and graph pin customization for editing, so there is no need to expose the internals to Blueprints.
 */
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

        public static QueryEvaluator Build(GameplayTagQuery Query)
        {
            var evaluator = new QueryEvaluator() { query = Query, curStreamIdx = 0, readError = false };
            return evaluator;
        }

        /** Evaluates the query against the given tag container and returns the result (true if matching, false otherwise). */
        public bool Eval(GameplayTagContainer Tags)
        {
            curStreamIdx = 0;
            if (readError)
            {
                return false;
            }

            var bRet = false;

            var bHasRootExpression = GetToken();
            if (!readError && bHasRootExpression > 0)
            {
                bRet = EvalExpr(Tags);
            }

            Assert.IsTrue(curStreamIdx == query.QueryTokenStream.Count);
            return bRet;
        }

        /** Parses the token stream into an Expr. */
        public void Read(out GameplayTagQueryExpression E)
        {
            E = new GameplayTagQueryExpression();
            curStreamIdx = 0;

            if (query.QueryTokenStream.Count > 0)
            {
                if (!readError)
                {
                    var bHasRootExpression = GetToken();
                    if (!readError && bHasRootExpression > 0)
                    {
                        ReadExpr(ref E);
                    }
                }

                Assert.IsTrue(curStreamIdx == query.QueryTokenStream.Count);
            }
        }

        private void ReadExpr(ref GameplayTagQueryExpression E)
        {
            E.SetExprType((GameplayTagQueryExprType)GetToken());
            if (readError)
            {
                return;
            }

            if (E.UsesTagSet())
            {
                // parse tag set
                var NumTags = GetToken();
                if (readError)
                {
                    return;
                }

                for (int Idx = 0; Idx < NumTags; ++Idx)
                {
                    var TagIdx = GetToken();
                    if (readError)
                    {
                        return;
                    }

                    var Tag = query.GetTagFromIndex(TagIdx);
                    E.AddTag(Tag);
                }
            }
            else if (E.UsesExprSet())
            {
                // parse expr set
                var NumExprs = GetToken();
                if (readError)
                {
                    return;
                }

                for (int Idx = 0; Idx < NumExprs; ++Idx)
                {
                    var Exp = new GameplayTagQueryExpression();
                    ReadExpr(ref Exp);
                    E.AddExpr(Exp);
                }
            }
        }

        private bool EvalAnyTagsMatch(GameplayTagContainer Tags, bool bSkip)
        {
            var bShortCircuit = bSkip;
            var Result = false;

            // parse tagset
            var NumTags = GetToken();
            if (readError)
            {
                return false;
            }

            for (int Idx = 0; Idx < NumTags; ++Idx)
            {
                var TagIdx = GetToken();
                if (readError)
                {
                    return false;
                }

                if (bShortCircuit == false)
                {
                    var Tag = query.GetTagFromIndex(TagIdx);
                    var bHasTag = Tags.HasTag(Tag);
                    if (bHasTag)
                    {
                        // one match is sufficient for a true result!
                        bShortCircuit = true;
                        Result = true;
                    }
                }
            }

            return Result;
        }

        private bool EvalAllTagsMatch(GameplayTagContainer Tags, bool bSkip)
        {
            var bShortCircuit = bSkip;

            // assume true until proven otherwise
            var Result = true;

            // parse tagset
            var NumTags = GetToken();
            if (readError)
            {
                return false;
            }

            for (int Idx = 0; Idx < NumTags; ++Idx)
            {
                var TagIdx = GetToken();
                if (readError)
                {
                    return false;
                }

                if (bShortCircuit == false)
                {
                    var Tag = query.GetTagFromIndex(TagIdx);
                    var bHasTag = Tags.HasTag(Tag);
                    if (!bHasTag)
                    {
                        // one failed match is sufficient for a false result
                        bShortCircuit = true;
                        Result = false;
                    }
                }
            }

            return Result;
        }

        private bool EvalNoTagsMatch(GameplayTagContainer Tags, bool bSkip)
        {
            var bShortCircuit = bSkip;

            // assume true until proven otherwise
            var Result = true;

            // parse tagset
            var NumTags = GetToken();
            if (readError)
            {
                return false;
            }

            for (int Idx = 0; Idx < NumTags; ++Idx)
            {
                var TagIdx = GetToken();
                if (readError)
                {
                    return false;
                }

                if (!bShortCircuit)
                {
                    var Tag = query.GetTagFromIndex(TagIdx);
                    var bHasTag = Tags.HasTag(Tag);
                    if (bHasTag)
                    {
                        // one match is sufficient for a false result
                        bShortCircuit = true;
                        Result = false;
                    }
                }
            }

            return Result;
        }

        private bool EvalAnyExprMatch(GameplayTagContainer Tags, bool bSkip)
        {
            var bShortCircuit = bSkip;

            // assume false until proven otherwise
            var Result = false;

            // parse exprset
            var NumExprs = GetToken();
            if (readError)
            {
                return false;
            }

            for (int Idx = 0; Idx < NumExprs; ++Idx)
            {
                var bExprResult = EvalExpr(Tags, bShortCircuit);
                if (!bShortCircuit && bExprResult)
                {
                    // one match is sufficient for true result
                    Result = true;
                    bShortCircuit = true;
                }
            }

            return Result;
        }

        private bool EvalAllExprMatch(GameplayTagContainer Tags, bool bSkip)
        {
            var bShortCircuit = bSkip;

            // assume true until proven otherwise
            var Result = true;

            // parse exprset
            var NumExprs = GetToken();
            if (readError)
            {
                return false;
            }

            for (int Idx = 0; Idx < NumExprs; ++Idx)
            {
                var bExprResult = EvalExpr(Tags, bShortCircuit);
                if (!bShortCircuit && !bExprResult)
                {
                    // one fail is sufficient for false result
                    Result = false;
                    bShortCircuit = true;
                }
            }

            return Result;
        }

        private bool EvalNoExprMatch(GameplayTagContainer Tags, bool bSkip)
        {
            var bShortCircuit = bSkip;

            // assume true until proven otherwise
            var Result = true;

            // parse exprset
            var NumExprs = GetToken();
            if (readError)
            {
                return false;
            }

            for (int Idx = 0; Idx < NumExprs; ++Idx)
            {
                var bExprResult = EvalExpr(Tags, bShortCircuit);
                if (!bShortCircuit && bExprResult)
                {
                    // one match is sufficient for fail result
                    Result = false;
                    bShortCircuit = true;
                }
            }

            return Result;
        }

        private bool EvalExpr(GameplayTagContainer Tags, bool bSkip = false)
        {
            var ExprType = (GameplayTagQueryExprType)GetToken();
            if (readError)
            {
                return false;
            }

            // emit exprdata
            switch (ExprType)
            {
                case GameplayTagQueryExprType.AnyTagsMatch:
                    return EvalAnyTagsMatch(Tags, bSkip);
                case GameplayTagQueryExprType.AllTagsMatch:
                    return EvalAllTagsMatch(Tags, bSkip);
                case GameplayTagQueryExprType.NoTagsMatch:
                    return EvalNoTagsMatch(Tags, bSkip);

                case GameplayTagQueryExprType.AnyExprMatch:
                    return EvalAnyExprMatch(Tags, bSkip);
                case GameplayTagQueryExprType.AllExprMatch:
                    return EvalAllExprMatch(Tags, bSkip);
                case GameplayTagQueryExprType.NoExprMatch:
                    return EvalNoExprMatch(Tags, bSkip);
            }

            Assert.IsTrue(false);
            return false;
        }

        /** Returns the next token in the stream. If there's a read error, sets bReadError and returns zero, so be sure to check that. */
        private ushort GetToken()
        {
            if (curStreamIdx >= 0 && curStreamIdx < query.QueryTokenStream.Count)
            {
                return query.QueryTokenStream[curStreamIdx++];
            }

            Debug.LogError("Error parsing GameplayTagQuery!");
            readError = true;
            return 0;
        }
    };

    public struct GameplayTagQueryExpression
    {
        /** Which type of expression this is. */
        public GameplayTagQueryExprType ExprType;

        /** Expression list, for expression types that need it */
        public List<GameplayTagQueryExpression> ExprSet;

        /** Tag list, for expression types that need it */
        public List<GameplayTag> TagSet;

        public void SetExprType(GameplayTagQueryExprType type)
        {
            ExprType = type;
            if (UsesExprSet())
            {
                if (ExprSet == null)
                {
                    ExprSet = new List<GameplayTagQueryExpression>();
                }
            }
            else if (UsesTagSet())
            {
                if (TagSet == null)
                {
                    TagSet = new List<GameplayTag>();
                }
            }
        }

        /** 
	 * Fluid syntax approach for setting the type of this expression. 
	 */
        public static GameplayTagQueryExpression AnyTagsMatch()
        {
            var expression = new GameplayTagQueryExpression
            {
                ExprType = GameplayTagQueryExprType.AnyTagsMatch,
                TagSet = new List<GameplayTag>()
            };

            return expression;
        }

        public static GameplayTagQueryExpression AllTagsMatch()
        {
            var expression = new GameplayTagQueryExpression
            {
                ExprType = GameplayTagQueryExprType.AllTagsMatch,
                TagSet = new List<GameplayTag>()
            };

            return expression;
        }

        public static GameplayTagQueryExpression NoTagsMatch()
        {
            var expression = new GameplayTagQueryExpression
            {
                ExprType = GameplayTagQueryExprType.NoTagsMatch,
                TagSet = new List<GameplayTag>()
            };

            return expression;
        }

        public static GameplayTagQueryExpression AnyExprMatch()
        {
            var expression = new GameplayTagQueryExpression
            {
                ExprType = GameplayTagQueryExprType.AnyExprMatch,
                ExprSet = new List<GameplayTagQueryExpression>(),
            };

            return expression;
        }

        public static GameplayTagQueryExpression AllExprMatch()
        {
            var expression = new GameplayTagQueryExpression
            {
                ExprType = GameplayTagQueryExprType.AllExprMatch,
                ExprSet = new List<GameplayTagQueryExpression>(),
            };

            return expression;
        }

        public static GameplayTagQueryExpression NoExprMatch()
        {
            var expression = new GameplayTagQueryExpression
            {
                ExprType = GameplayTagQueryExprType.NoExprMatch,
                ExprSet = new List<GameplayTagQueryExpression>(),
            };

            return expression;
        }

        public GameplayTagQueryExpression AddTag(string TagName)
        {
            Assert.IsTrue(UsesTagSet());
            var Tag = GameplayTagsManager.Instance.RequestGameplayTag(TagName);
            return AddTag(Tag);
        }

        public GameplayTagQueryExpression AddTag(GameplayTag Tag)
        {
            Assert.IsTrue(UsesTagSet());
            TagSet.Add(Tag);
            return this;
        }

        public GameplayTagQueryExpression AddTags(GameplayTagContainer Tags)
        {
            Assert.IsTrue(UsesTagSet());
            var ts = Tags.GetGameplayTags();
            TagSet.AddRange(ts);
            return this;
        }

        public GameplayTagQueryExpression AddExpr(GameplayTagQueryExpression Expr)
        {
            Assert.IsTrue(UsesExprSet());
            ExprSet.Add(Expr);
            return this;
        }

        /** Writes this expression to the given token stream. */
        public void EmitTokens(List<ushort> TokenStream, List<GameplayTag> TagDictionary)
        {
            // emit exprtype
            TokenStream.Add((ushort)ExprType);

            // emit exprdata
            switch (ExprType)
            {
                case GameplayTagQueryExprType.AnyTagsMatch:
                case GameplayTagQueryExprType.AllTagsMatch:
                case GameplayTagQueryExprType.NoTagsMatch:
                {
                    // emit tagset
                    var NumTags = (ushort)TagSet.Count;
                    TokenStream.Add(NumTags);

                    foreach (GameplayTag Tag in TagSet)
                    {
                        TagDictionary.AddUnique(Tag, out var index);
                        var TagIdx = (ushort)index;
                        Assert.IsTrue(TagIdx <= 254); // we reserve token 255 for internal use, so 254 is max unique tags
                        TokenStream.Add(TagIdx);
                    }
                }
                    break;

                case GameplayTagQueryExprType.AnyExprMatch:
                case GameplayTagQueryExprType.AllExprMatch:
                case GameplayTagQueryExprType.NoExprMatch:
                {
                    // emit tagset
                    var NumExprs = (ushort)ExprSet.Count;
                    TokenStream.Add(NumExprs);

                    foreach (var E in ExprSet)
                    {
                        E.EmitTokens(TokenStream, TagDictionary);
                    }
                }
                    break;
            }
        }

        /** Returns true if this expression uses the tag data. */
        [MethodImpl((MethodImplOptions)256)]
        public bool UsesTagSet()
        {
            return ExprType.IsTagType();
        }

        /** Returns true if this expression uses the expression list data. */
        [MethodImpl((MethodImplOptions)256)]
        public bool UsesExprSet()
        {
            return ExprType.IsExprType();
        }
    }

    [Serializable]
    public struct GameplayTagQuery
    {
        /** List of tags referenced by this entire query. Token stream stored indices into this list. */
        public List<GameplayTag> TagDictionary;

        /** Stream representation of the actual hierarchical query */
        public List<ushort> QueryTokenStream;

        [MethodImpl((MethodImplOptions)256)]
        public static GameplayTagQuery MakeQuery_MatchAnyTags(GameplayTagContainer InTags)
        {
            return BuildQuery(GameplayTagQueryExpression.AnyTagsMatch().AddTags(InTags));
        }

        [MethodImpl((MethodImplOptions)256)]
        public static GameplayTagQuery MakeQuery_MatchAllTags(GameplayTagContainer InTags)
        {
            return BuildQuery(GameplayTagQueryExpression.AllTagsMatch().AddTags(InTags));
        }

        [MethodImpl((MethodImplOptions)256)]
        public static GameplayTagQuery MakeQuery_MatchNoTags(GameplayTagContainer InTags)
        {
            return BuildQuery(GameplayTagQueryExpression.NoTagsMatch().AddTags(InTags));
        }

        [MethodImpl((MethodImplOptions)256)]
        public static GameplayTagQuery MakeQuery_MatchTag(GameplayTag InTag)
        {
            return BuildQuery(GameplayTagQueryExpression.AllTagsMatch().AddTag(InTag));
        }

        /** Returns a gameplay tag from the tag dictionary */
        public GameplayTag GetTagFromIndex(int TagIdx)
        {
            Assert.IsTrue(TagIdx >= 0 && TagIdx < TagDictionary.Count);
            return TagDictionary[TagIdx];
        }

        public void ReplaceTagsFast(GameplayTagContainer Tags)
        {
            Assert.IsTrue(Tags.Count == TagDictionary.Count);
            TagDictionary.Clear();
            var ts = Tags.GetGameplayTags();
            TagDictionary.AddRange(ts);
        }

        /** Replaces existing tags with passed in tag. Does not modify the tag query expression logic. Useful when you need to cache off and update often used query. */
        public void ReplaceTagFast(GameplayTag Tag)
        {
            Assert.IsTrue(1 == TagDictionary.Count);
            TagDictionary.Clear();
            TagDictionary.Add(Tag);
        }

        /** Returns true if the given tags match this query, or false otherwise. */
        public bool Matches(GameplayTagContainer Tags)
        {
            var evaluator = QueryEvaluator.Build(this);
            return evaluator.Eval(Tags);
        }

        /** Returns true if this query is empty, false otherwise. */
        public bool IsEmpty
        {
            get { return QueryTokenStream == null || QueryTokenStream.Count == 0; }
        }

        /** Resets this query to its default empty state. */
        public void Clear()
        {
            TagDictionary.Clear();
            QueryTokenStream.Clear();
        }

        /** Static function to assemble and return a query. */
        public static GameplayTagQuery BuildQuery(GameplayTagQueryExpression RootQueryExpr)
        {
            // Reserve size here is arbitrary, goal is to minimizing reallocs while being respectful of mem usage
            var tagQuery = new GameplayTagQuery { QueryTokenStream = new List<ushort>(128), TagDictionary = new List<GameplayTag>(32) };

            // emit the query
            tagQuery.QueryTokenStream.Add(1); // true to indicate is has a root expression
            RootQueryExpr.EmitTokens(tagQuery.QueryTokenStream, tagQuery.TagDictionary);

            return tagQuery;
        }

        /** Builds a GameplayTagQueryExpression from this query. */
        public void GetQueryExpr(out GameplayTagQueryExpression OutExpr)
        {
            // build the FExpr tree from the token stream and return it
            var evaluator = QueryEvaluator.Build(this);
            evaluator.Read(out OutExpr);
        }
    }
}