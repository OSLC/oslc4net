/*******************************************************************************
 * Copyright (c) 2013 IBM Corporation.
 * Copyright (c) 2026 Andrii Berezovskyi and OSLC4Net contributors.
 *
 * All rights reserved. This program and the accompanying materials
 * are made available under the terms of the Eclipse Public License v1.0
 * and Eclipse Distribution License v. 1.0 which accompanies this distribution.
 *
 * The Eclipse Public License is available at http://www.eclipse.org/legal/epl-v10.html
 * and the Eclipse Distribution License is available at
 * http://www.eclipse.org/org/documents/edl-v10.php.
 *
 * Contributors:
 *     Steve Pitschke  - initial API and implementation
 *******************************************************************************/

using Antlr.Runtime.Tree;

namespace OSLC4Net.Core.Query.Impl;

sealed class WhereClauseImpl : CompoundTermImpl, WhereClause
{
    public WhereClauseImpl(CommonTree tree, IDictionary<string, string> prefixMap)
        : base(tree, true, prefixMap) { }

    public WhereClauseImpl(string errorReason)
        : base(null, true, new Dictionary<string, string>(StringComparer.Ordinal))
    {
        IsError = true;
        ErrorReason = errorReason;
    }

    public bool IsError { get; }
    public string? ErrorReason { get; }
}
