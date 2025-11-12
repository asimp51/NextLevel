/*!
 * Quill Editor v1.3.7
 * https://quilljs.com/
 * Copyright (c) 2014, Jason Chen
 * Copyright (c) 2013, salesforce.com
 */
function(e, t) {
    "object" == typeof exports && "object" == typeof module ? module.exports = t() : "function" == typeof define && define.amd ? define([], t) : "object" == typeof exports ? exports.Quill = t() : e.Quill = t()
}("undefined" != typeof self ? self : this, (function() {
    return function(e) {
        var t = {};

        function n(i) {
            if (t[i]) return t[i].exports;
            var a = t[i] = {
                i: i,
                l: !1,
                exports: {}
            };
            return e[i].call(a.exports, a, a.exports, n), a.l = !0, a.exports
        }
        return n.m = e, n.c = t, n.d = function(e, t, i) {
            n.o(e, t) || Object.defineProperty(e, t, {
                configurable: !1,
                enumerable: !0,
                get: i
            })
        }, n.n = function(e) {
            var t = e && e.__esModule ? function() {
                return e.default
            } : function() {
                return e
            };
            return n.d(t, "a", t), t
        }, n.o = function(e, t) {
            return Object.prototype.hasOwnProperty.call(e, t)
        }, n.p = "", n(n.s = 109)
    }([function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i = n(17),
            a = n(18),
            r = n(19),
            o = n(45),
            s = n(46),
            l = n(47),
            u = n(48),
            c = n(49),
            d = n(12),
            h = n(32),
            f = n(33),
            p = n(31),
            m = n(1),
            g = {
                Scope: m.Scope,
                create: m.create,
                find: m.find,
                query: m.query,
                register: m.register,
                Container: i.default,
                Format: a.default,
                Leaf: r.default,
                Embed: u.default,
                Scroll: o.default,
                Block: l.default,
                Inline: s.default,
                Text: c.default,
                Attributor: {
                    Attribute: d.default,
                    Class: h.default,
                    Style: f.default,
                    Store: p.default
                }
            };
        t.default = g
    }, function(e, t, n) {
        "use strict";
        var i, a = this && this.__extends || (i = Object.setPrototypeOf || {
                __proto__: []
            }
            instanceof Array && function(e, t) {
                e.__proto__ = t
            } || function(e, t) {
                for (var n in t) t.hasOwnProperty(n) && (e[n] = t[n])
            },
            function(e, t) {
                function n() {
                    this.constructor = e
                }
                i(e, t), e.prototype = null === t ? Object.create(t) : (n.prototype = t.prototype, new n)
            });
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var r = function(e) {
            function t(t) {
                var n = this;
                return t = "[Parchment] " + t, (n = e.call(this, t) || this).message = t, n.name = n.constructor.name, n
            }
            return a(t, e), t
        }(Error);
        t.ParchmentError = r;
        var o, s = {},
            l = {},
            u = {},
            c = {};

        function d(e, t) {
            var n;
            if (void 0 === t && (t = o.ANY), "string" == typeof e) n = c[e] || s[e];
            else if (e instanceof Text || e.nodeType === Node.TEXT_NODE) n = c.text;
            else if ("number" == typeof e) e & o.LEVEL & o.BLOCK ? n = c.block : e & o.LEVEL & o.INLINE && (n = c.inline);
            else if (e instanceof HTMLElement) {
                var i = (e.getAttribute("class") || "").split(/\s+/);
                for (var a in i)
                    if (n = l[i[a]]) break;
                n = n || u[e.tagName]
            }
            return null == n ? null : t & o.LEVEL & n.scope && t & o.TYPE & n.scope ? n : null
        }
        t.DATA_KEY = "__blot",
            function(e) {
                e[e.TYPE = 3] = "TYPE", e[e.LEVEL = 12] = "LEVEL", e[e.ATTRIBUTE = 13] = "ATTRIBUTE", e[e.BLOT = 14] = "BLOT", e[e.INLINE = 7] = "INLINE", e[e.BLOCK = 11] = "BLOCK", e[e.BLOCK_BLOT = 10] = "BLOCK_BLOT", e[e.INLINE_BLOT = 6] = "INLINE_BLOT", e[e.BLOCK_ATTRIBUTE = 9] = "BLOCK_ATTRIBUTE", e[e.INLINE_ATTRIBUTE = 5] = "INLINE_ATTRIBUTE", e[e.ANY = 15] = "ANY"
            }(o = t.Scope || (t.Scope = {})), t.create = function(e, t) {
                var n = d(e);
                if (null == n) throw new r("Unable to create " + e + " blot");
                var i = n,
                    a = e instanceof Node || e.nodeType === Node.TEXT_NODE ? e : i.create(t);
                return new i(a, t)
            }, t.find = function e(n, i) {
                return void 0 === i && (i = !1), null == n ? null : null != n[t.DATA_KEY] ? n[t.DATA_KEY].blot : i ? e(n.parentNode, i) : null
            }, t.query = d, t.register = function e() {
                for (var t = [], n = 0; n < arguments.length; n++) t[n] = arguments[n];
                if (t.length > 1) return t.map((function(t) {
                    return e(t)
                }));
                var i = t[0];
                if ("string" != typeof i.blotName && "string" != typeof i.attrName) throw new r("Invalid definition");
                if ("abstract" === i.blotName) throw new r("Cannot register abstract class");
                if (c[i.blotName || i.attrName] = i, "string" == typeof i.keyName) s[i.keyName] = i;
                else if (null != i.className && (l[i.className] = i), null != i.tagName) {
                    Array.isArray(i.tagName) ? i.tagName = i.tagName.map((function(e) {
                        return e.toUpperCase()
                    })) : i.tagName = i.tagName.toUpperCase();
                    var a = Array.isArray(i.tagName) ? i.tagName : [i.tagName];
                    a.forEach((function(e) {
                        null != u[e] && null != i.className || (u[e] = i)
                    }))
                }
                return i
            }
    }, function(e, t, n) {
        var i = n(51),
            a = n(11),
            r = n(3),
            o = n(20),
            s = String.fromCharCode(0),
            l = function(e) {
                Array.isArray(e) ? this.ops = e : null != e && Array.isArray(e.ops) ? this.ops = e.ops : this.ops = []
            };
        l.prototype.insert = function(e, t) {
            var n = {};
            return 0 === e.length ? this : (n.insert = e, null != t && "object" == typeof t && Object.keys(t).length > 0 && (n.attributes = t), this.push(n))
        }, l.prototype.delete = function(e) {
            return e <= 0 ? this : this.push({
                delete: e
            })
        }, l.prototype.retain = function(e, t) {
            if (e <= 0) return this;
            var n = {
                retain: e
            };
            return null != t && "object" == typeof t && Object.keys(t).length > 0 && (n.attributes = t), this.push(n)
        }, l.prototype.push = function(e) {
            var t = this.ops.length,
                n = this.ops[t - 1];
            if (e = r(!0, {}, e), "object" == typeof n) {
                if ("number" == typeof e.delete && "number" == typeof n.delete) return this.ops[t - 1] = {
                    delete: n.delete + e.delete
                }, this;
                if ("number" == typeof n.delete && null != e.insert && (t -= 1, "object" != typeof(n = this.ops[t - 1]))) return this.ops.unshift(e), this;
                if (a(e.attributes, n.attributes)) {
                    if ("string" == typeof e.insert && "string" == typeof n.insert) return this.ops[t - 1] = {
                        insert: n.insert + e.insert
                    }, "object" == typeof e.attributes && (this.ops[t - 1].attributes = e.attributes), this;
                    if ("number" == typeof e.retain && "number" == typeof n.retain) return this.ops[t - 1] = {
                        retain: n.retain + e.retain
                    }, "object" == typeof e.attributes && (this.ops[t - 1].attributes = e.attributes), this
                }
            }
            return t === this.ops.length ? this.ops.push(e) : this.ops.splice(t, 0, e), this
        }, l.prototype.chop = function() {
            var e = this.ops[this.ops.length - 1];
            return e && e.retain && !e.attributes && this.ops.pop(), this
        }, l.prototype.filter = function(e) {
            return this.ops.filter(e)
        }, l.prototype.forEach = function(e) {
            this.ops.forEach(e)
        }, l.prototype.map = function(e) {
            return this.ops.map(e)
        }, l.prototype.partition = function(e) {
            var t = [],
                n = [];
            return this.forEach((function(i) {
                (e(i) ? t : n).push(i)
            })), [t, n]
        }, l.prototype.reduce = function(e, t) {
            return this.ops.reduce(e, t)
        }, l.prototype.changeLength = function() {
            return this.reduce((function(e, t) {
                return t.insert ? e + o.length(t) : t.delete ? e - t.delete : e
            }), 0)
        }, l.prototype.length = function() {
            return this.reduce((function(e, t) {
                return e + o.length(t)
            }), 0)
        }, l.prototype.slice = function(e, t) {
            e = e || 0, "number" != typeof t && (t = 1 / 0);
            for (var n = [], i = o.iterator(this.ops), a = 0; a < t && i.hasNext();) {
                var r;
                a < e ? r = i.next(e - a) : (r = i.next(t - a), n.push(r)), a += o.length(r)
            }
            return new l(n)
        }, l.prototype.compose = function(e) {
            var t = o.iterator(this.ops),
                n = o.iterator(e.ops),
                i = [],
                r = n.peek();
            if (null != r && "number" == typeof r.retain && null == r.attributes) {
                for (var s = r.retain;
                    "insert" === t.peekType() && t.peekLength() <= s;) s -= t.peekLength(), i.push(t.next());
                r.retain - s > 0 && n.next(r.retain - s)
            }
            for (var u = new l(i); t.hasNext() || n.hasNext();)
                if ("insert" === n.peekType()) u.push(n.next());
                else if ("delete" === t.peekType()) u.push(t.next());
            else {
                var c = Math.min(t.peekLength(), n.peekLength()),
                    d = t.next(c),
                    h = n.next(c);
                if ("number" == typeof h.retain) {
                    var f = {};
                    "number" == typeof d.retain ? f.retain = c : f.insert = d.insert;
                    var p = o.attributes.compose(d.attributes, h.attributes, "number" == typeof d.retain);
                    if (p && (f.attributes = p), u.push(f), !n.hasNext() && a(u.ops[u.ops.length - 1], f)) {
                        var m = new l(t.rest());
                        return u.concat(m).chop()
                    }
                } else "number" == typeof h.delete && "number" == typeof d.retain && u.push(h)
            }
            return u.chop()
        }, l.prototype.concat = function(e) {
            var t = new l(this.ops.slice());
            return e.ops.length > 0 && (t.push(e.ops[0]), t.ops = t.ops.concat(e.ops.slice(1))), t
        }, l.prototype.diff = function(e, t) {
            if (this.ops === e.ops) return new l;
            var n = [this, e].map((function(t) {
                    return t.map((function(n) {
                        if (null != n.insert) return "string" == typeof n.insert ? n.insert : s;
                        throw new Error("diff() called " + (t === e ? "on" : "with") + " non-document")
                    })).join("")
                })),
                r = new l,
                u = i(n[0], n[1], t),
                c = o.iterator(this.ops),
                d = o.iterator(e.ops);
            return u.forEach((function(e) {
                for (var t = e[1].length; t > 0;) {
                    var n = 0;
                    switch (e[0]) {
                        case i.INSERT:
                            n = Math.min(d.peekLength(), t), r.push(d.next(n));
                            break;
                        case i.DELETE:
                            n = Math.min(t, c.peekLength()), c.next(n), r.delete(n);
                            break;
                        case i.EQUAL:
                            n = Math.min(c.peekLength(), d.peekLength(), t);
                            var s = c.next(n),
                                l = d.next(n);
                            a(s.insert, l.insert) ? r.retain(n, o.attributes.diff(s.attributes, l.attributes)) : r.push(l).delete(n)
                    }
                    t -= n
                }
            })), r.chop()
        }, l.prototype.eachLine = function(e, t) {
            t = t || "\n";
            for (var n = o.iterator(this.ops), i = new l, a = 0; n.hasNext();) {
                if ("insert" !== n.peekType()) return;
                var r = n.peek(),
                    s = o.length(r) - n.peekLength(),
                    u = "string" == typeof r.insert ? r.insert.indexOf(t, s) - s : -1;
                if (u < 0) i.push(n.next());
                else if (u > 0) i.push(n.next(u));
                else {
                    if (!1 === e(i, n.next(1).attributes || {}, a)) return;
                    a += 1, i = new l
                }
            }
            i.length() > 0 && e(i, {}, a)
        }, l.prototype.transform = function(e, t) {
            if (t = !!t, "number" == typeof e) return this.transformPosition(e, t);
            for (var n = o.iterator(this.ops), i = o.iterator(e.ops), a = new l; n.hasNext() || i.hasNext();)
                if ("insert" !== n.peekType() || !t && "insert" === i.peekType())
                    if ("insert" === i.peekType()) a.push(i.next());
                    else {
                        var r = Math.min(n.peekLength(), i.peekLength()),
                            s = n.next(r),
                            u = i.next(r);
                        if (s.delete) continue;
                        u.delete ? a.push(u) : a.retain(r, o.attributes.transform(s.attributes, u.attributes, t))
                    }
            else a.retain(o.length(n.next()));
            return a.chop()
        }, l.prototype.transformPosition = function(e, t) {
            t = !!t;
            for (var n = o.iterator(this.ops), i = 0; n.hasNext() && i <= e;) {
                var a = n.peekLength(),
                    r = n.peekType();
                n.next(), "delete" !== r ? ("insert" === r && (i < e || !t) && (e += a), i += a) : e -= Math.min(a, e - i)
            }
            return e
        }, e.exports = l
    }, function(e, t) {
        "use strict";
        var n = Object.prototype.hasOwnProperty,
            i = Object.prototype.toString,
            a = Object.defineProperty,
            r = Object.getOwnPropertyDescriptor,
            o = function(e) {
                return "function" == typeof Array.isArray ? Array.isArray(e) : "[object Array]" === i.call(e)
            },
            s = function(e) {
                if (!e || "[object Object]" !== i.call(e)) return !1;
                var t, a = n.call(e, "constructor"),
                    r = e.constructor && e.constructor.prototype && n.call(e.constructor.prototype, "isPrototypeOf");
                if (e.constructor && !a && !r) return !1;
                for (t in e);
                return void 0 === t || n.call(e, t)
            },
            l = function(e, t) {
                a && "__proto__" === t.name ? a(e, t.name, {
                    enumerable: !0,
                    configurable: !0,
                    value: t.newValue,
                    writable: !0
                }) : e[t.name] = t.newValue
            },
            u = function(e, t) {
                if ("__proto__" === t) {
                    if (!n.call(e, t)) return;
                    if (r) return r(e, t).value
                }
                return e[t]
            };
        e.exports = function e() {
            var t, n, i, a, r, c, d = arguments[0],
                h = 1,
                f = arguments.length,
                p = !1;
            for ("boolean" == typeof d && (p = d, d = arguments[1] || {}, h = 2), (null == d || "object" != typeof d && "function" != typeof d) && (d = {}); h < f; ++h)
                if (null != (t = arguments[h]))
                    for (n in t) i = u(d, n), d !== (a = u(t, n)) && (p && a && (s(a) || (r = o(a))) ? (r ? (r = !1, c = i && o(i) ? i : []) : c = i && s(i) ? i : {}, l(d, {
                        name: n,
                        newValue: e(p, c, a)
                    })) : void 0 !== a && l(d, {
                        name: n,
                        newValue: a
                    }));
            return d
        }
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.default = t.BlockEmbed = t.bubbleFormats = void 0;
        var i = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            a = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            r = d(n(3)),
            o = d(n(2)),
            s = d(n(0)),
            l = d(n(16)),
            u = d(n(6)),
            c = d(n(7));

        function d(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }

        function h(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function f(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }

        function p(e, t) {
            if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
            e.prototype = Object.create(t && t.prototype, {
                constructor: {
                    value: e,
                    enumerable: !1,
                    writable: !0,
                    configurable: !0
                }
            }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
        }
        var m = function(e) {
            function t() {
                return h(this, t), f(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
            }
            return p(t, e), i(t, [{
                key: "attach",
                value: function() {
                    a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "attach", this).call(this), this.attributes = new s.default.Attributor.Store(this.domNode)
                }
            }, {
                key: "delta",
                value: function() {
                    return (new o.default).insert(this.value(), (0, r.default)(this.formats(), this.attributes.values()))
                }
            }, {
                key: "format",
                value: function(e, t) {
                    var n = s.default.query(e, s.default.Scope.BLOCK_ATTRIBUTE);
                    null != n && this.attributes.attribute(n, t)
                }
            }, {
                key: "formatAt",
                value: function(e, t, n, i) {
                    this.format(n, i)
                }
            }, {
                key: "insertAt",
                value: function(e, n, i) {
                    if ("string" == typeof n && n.endsWith("\n")) {
                        var r = s.default.create(g.blotName);
                        this.parent.insertBefore(r, 0 === e ? this : this.next), r.insertAt(0, n.slice(0, -1))
                    } else a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "insertAt", this).call(this, e, n, i)
                }
            }]), t
        }(s.default.Embed);
        m.scope = s.default.Scope.BLOCK_BLOT;
        var g = function(e) {
            function t(e) {
                h(this, t);
                var n = f(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this, e));
                return n.cache = {}, n
            }
            return p(t, e), i(t, [{
                key: "delta",
                value: function() {
                    return null == this.cache.delta && (this.cache.delta = this.descendants(s.default.Leaf).reduce((function(e, t) {
                        return 0 === t.length() ? e : e.insert(t.value(), v(t))
                    }), new o.default).insert("\n", v(this))), this.cache.delta
                }
            }, {
                key: "deleteAt",
                value: function(e, n) {
                    a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "deleteAt", this).call(this, e, n), this.cache = {}
                }
            }, {
                key: "formatAt",
                value: function(e, n, i, r) {
                    n <= 0 || (s.default.query(i, s.default.Scope.BLOCK) ? e + n === this.length() && this.format(i, r) : a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "formatAt", this).call(this, e, Math.min(n, this.length() - e - 1), i, r), this.cache = {})
                }
            }, {
                key: "insertAt",
                value: function(e, n, i) {
                    if (null != i) return a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "insertAt", this).call(this, e, n, i);
                    if (0 !== n.length) {
                        var r = n.split("\n"),
                            o = r.shift();
                        o.length > 0 && (e < this.length() - 1 || null == this.children.tail ? a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "insertAt", this).call(this, Math.min(e, this.length() - 1), o) : this.children.tail.insertAt(this.children.tail.length(), o), this.cache = {});
                        var s = this;
                        r.reduce((function(e, t) {
                            return (s = s.split(e, !0)).insertAt(0, t), t.length
                        }), e + o.length)
                    }
                }
            }, {
                key: "insertBefore",
                value: function(e, n) {
                    var i = this.children.head;
                    a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "insertBefore", this).call(this, e, n), i instanceof l.default && i.remove(), this.cache = {}
                }
            }, {
                key: "length",
                value: function() {
                    return null == this.cache.length && (this.cache.length = a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "length", this).call(this) + 1), this.cache.length
                }
            }, {
                key: "moveChildren",
                value: function(e, n) {
                    a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "moveChildren", this).call(this, e, n), this.cache = {}
                }
            }, {
                key: "optimize",
                value: function(e) {
                    a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "optimize", this).call(this, e), this.cache = {}
                }
            }, {
                key: "path",
                value: function(e) {
                    return a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "path", this).call(this, e, !0)
                }
            }, {
                key: "removeChild",
                value: function(e) {
                    a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "removeChild", this).call(this, e), this.cache = {}
                }
            }, {
                key: "split",
                value: function(e) {
                    var n = arguments.length > 1 && void 0 !== arguments[1] && arguments[1];
                    if (n && (0 === e || e >= this.length() - 1)) {
                        var i = this.clone();
                        return 0 === e ? (this.parent.insertBefore(i, this), this) : (this.parent.insertBefore(i, this.next), i)
                    }
                    var r = a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "split", this).call(this, e, n);
                    return this.cache = {}, r
                }
            }]), t
        }(s.default.Block);

        function v(e) {
            var t = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : {};
            return null == e ? t : ("function" == typeof e.formats && (t = (0, r.default)(t, e.formats())), null == e.parent || "scroll" == e.parent.blotName || e.parent.statics.scope !== e.statics.scope ? t : v(e.parent, t))
        }
        g.blotName = "block", g.tagName = "P", g.defaultChild = "break", g.allowedChildren = [u.default, s.default.Embed, c.default], t.bubbleFormats = v, t.BlockEmbed = m, t.default = g
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.default = t.overload = t.expandConfig = void 0;
        var i = "function" == typeof Symbol && "symbol" == typeof Symbol.iterator ? function(e) {
                return typeof e
            } : function(e) {
                return e && "function" == typeof Symbol && e.constructor === Symbol && e !== Symbol.prototype ? "symbol" : typeof e
            },
            a = function(e, t) {
                if (Array.isArray(e)) return e;
                if (Symbol.iterator in Object(e)) return function(e, t) {
                    var n = [],
                        i = !0,
                        a = !1,
                        r = void 0;
                    try {
                        for (var o, s = e[Symbol.iterator](); !(i = (o = s.next()).done) && (n.push(o.value), !t || n.length !== t); i = !0);
                    } catch (e) {
                        a = !0, r = e
                    } finally {
                        try {
                            !i && s.return && s.return()
                        } finally {
                            if (a) throw r
                        }
                    }
                    return n
                }(e, t);
                throw new TypeError("Invalid attempt to destructure non-iterable instance")
            },
            r = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }();
        n(50);
        var o = g(n(2)),
            s = g(n(14)),
            l = g(n(8)),
            u = g(n(9)),
            c = g(n(0)),
            d = n(15),
            h = g(d),
            f = g(n(3)),
            p = g(n(10)),
            m = g(n(34));

        function g(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }

        function v(e, t, n) {
            return t in e ? Object.defineProperty(e, t, {
                value: n,
                enumerable: !0,
                configurable: !0,
                writable: !0
            }) : e[t] = n, e
        }

        function y(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }
        var b = (0, p.default)("quill"),
            _ = function() {
                function e(t) {
                    var n = this,
                        i = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : {};
                    if (y(this, e), this.options = x(t, i), this.container = this.options.container, null == this.container) return b.error("Invalid Quill container", t);
                    this.options.debug && e.debug(this.options.debug);
                    var a = this.container.innerHTML.trim();
                    this.container.classList.add("ql-container"), this.container.innerHTML = "", this.container.__quill = this, this.root = this.addContainer("ql-editor"), this.root.classList.add("ql-blank"), this.root.setAttribute("data-gramm", !1), this.scrollingContainer = this.options.scrollingContainer || this.root, this.emitter = new l.default, this.scroll = c.default.create(this.root, {
                        emitter: this.emitter,
                        whitelist: this.options.formats
                    }), this.editor = new s.default(this.scroll), this.selection = new h.default(this.scroll, this.emitter), this.theme = new this.options.theme(this, this.options), this.keyboard = this.theme.addModule("keyboard"), this.clipboard = this.theme.addModule("clipboard"), this.history = this.theme.addModule("history"), this.theme.init(), this.emitter.on(l.default.events.EDITOR_CHANGE, (function(e) {
                        e === l.default.events.TEXT_CHANGE && n.root.classList.toggle("ql-blank", n.editor.isBlank())
                    })), this.emitter.on(l.default.events.SCROLL_UPDATE, (function(e, t) {
                        var i = n.selection.lastRange,
                            a = i && 0 === i.length ? i.index : void 0;
                        w.call(n, (function() {
                            return n.editor.update(null, t, a)
                        }), e)
                    }));
                    var r = this.clipboard.convert("<div class='ql-editor' style=\"white-space: normal;\">" + a + "<p><br></p></div>");
                    this.setContents(r), this.history.clear(), this.options.placeholder && this.root.setAttribute("data-placeholder", this.options.placeholder), this.options.readOnly && this.disable()
                }
                return r(e, null, [{
                    key: "debug",
                    value: function(e) {
                        !0 === e && (e = "log"), p.default.level(e)
                    }
                }, {
                    key: "find",
                    value: function(e) {
                        return e.__quill || c.default.find(e)
                    }
                }, {
                    key: "import",
                    value: function(e) {
                        return null == this.imports[e] && b.error("Cannot import " + e + ". Are you sure it was registered?"), this.imports[e]
                    }
                }, {
                    key: "register",
                    value: function(e, t) {
                        var n = this,
                            i = arguments.length > 2 && void 0 !== arguments[2] && arguments[2];
                        if ("string" != typeof e) {
                            var a = e.attrName || e.blotName;
                            "string" == typeof a ? this.register("formats/" + a, e, t) : Object.keys(e).forEach((function(i) {
                                n.register(i, e[i], t)
                            }))
                        } else null == this.imports[e] || i || b.warn("Overwriting " + e + " with", t), this.imports[e] = t, (e.startsWith("blots/") || e.startsWith("formats/")) && "abstract" !== t.blotName ? c.default.register(t) : e.startsWith("modules") && "function" == typeof t.register && t.register()
                    }
                }]), r(e, [{
                    key: "addContainer",
                    value: function(e) {
                        var t = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : null;
                        if ("string" == typeof e) {
                            var n = e;
                            (e = document.createElement("div")).classList.add(n)
                        }
                        return this.container.insertBefore(e, t), e
                    }
                }, {
                    key: "blur",
                    value: function() {
                        this.selection.setRange(null)
                    }
                }, {
                    key: "deleteText",
                    value: function(e, t, n) {
                        var i = this,
                            r = k(e, t, n),
                            o = a(r, 4);
                        return e = o[0], t = o[1], n = o[3], w.call(this, (function() {
                            return i.editor.deleteText(e, t)
                        }), n, e, -1 * t)
                    }
                }, {
                    key: "disable",
                    value: function() {
                        this.enable(!1)
                    }
                }, {
                    key: "enable",
                    value: function() {
                        var e = !(arguments.length > 0 && void 0 !== arguments[0]) || arguments[0];
                        this.scroll.enable(e), this.container.classList.toggle("ql-disabled", !e)
                    }
                }, {
                    key: "focus",
                    value: function() {
                        var e = this.scrollingContainer.scrollTop;
                        this.selection.focus(), this.scrollingContainer.scrollTop = e, this.scrollIntoView()
                    }
                }, {
                    key: "format",
                    value: function(e, t) {
                        var n = this,
                            i = arguments.length > 2 && void 0 !== arguments[2] ? arguments[2] : l.default.sources.API;
                        return w.call(this, (function() {
                            var i = n.getSelection(!0),
                                a = new o.default;
                            if (null == i) return a;
                            if (c.default.query(e, c.default.Scope.BLOCK)) a = n.editor.formatLine(i.index, i.length, v({}, e, t));
                            else {
                                if (0 === i.length) return n.selection.format(e, t), a;
                                a = n.editor.formatText(i.index, i.length, v({}, e, t))
                            }
                            return n.setSelection(i, l.default.sources.SILENT), a
                        }), i)
                    }
                }, {
                    key: "formatLine",
                    value: function(e, t, n, i, r) {
                        var o, s = this,
                            l = k(e, t, n, i, r),
                            u = a(l, 4);
                        return e = u[0], t = u[1], o = u[2], r = u[3], w.call(this, (function() {
                            return s.editor.formatLine(e, t, o)
                        }), r, e, 0)
                    }
                }, {
                    key: "formatText",
                    value: function(e, t, n, i, r) {
                        var o, s = this,
                            l = k(e, t, n, i, r),
                            u = a(l, 4);
                        return e = u[0], t = u[1], o = u[2], r = u[3], w.call(this, (function() {
                            return s.editor.formatText(e, t, o)
                        }), r, e, 0)
                    }
                }, {
                    key: "getBounds",
                    value: function(e) {
                        var t = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : 0,
                            n = void 0;
                        n = "number" == typeof e ? this.selection.getBounds(e, t) : this.selection.getBounds(e.index, e.length);
                        var i = this.container.getBoundingClientRect();
                        return {
                            bottom: n.bottom - i.top,
                            height: n.height,
                            left: n.left - i.left,
                            right: n.right - i.left,
                            top: n.top - i.top,
                            width: n.width
                        }
                    }
                }, {
                    key: "getContents",
                    value: function() {
                        var e = arguments.length > 0 && void 0 !== arguments[0] ? arguments[0] : 0,
                            t = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : this.getLength() - e,
                            n = k(e, t),
                            i = a(n, 2);
                        return e = i[0], t = i[1], this.editor.getContents(e, t)
                    }
                }, {
                    key: "getFormat",
                    value: function() {
                        var e = arguments.length > 0 && void 0 !== arguments[0] ? arguments[0] : this.getSelection(!0),
                            t = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : 0;
                        return "number" == typeof e ? this.editor.getFormat(e, t) : this.editor.getFormat(e.index, e.length)
                    }
                }, {
                    key: "getIndex",
                    value: function(e) {
                        return e.offset(this.scroll)
                    }
                }, {
                    key: "getLength",
                    value: function() {
                        return this.scroll.length()
                    }
                }, {
                    key: "getLeaf",
                    value: function(e) {
                        return this.scroll.leaf(e)
                    }
                }, {
                    key: "getLine",
                    value: function(e) {
                        return this.scroll.line(e)
                    }
                }, {
                    key: "getLines",
                    value: function() {
                        var e = arguments.length > 0 && void 0 !== arguments[0] ? arguments[0] : 0,
                            t = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : Number.MAX_VALUE;
                        return "number" != typeof e ? this.scroll.lines(e.index, e.length) : this.scroll.lines(e, t)
                    }
                }, {
                    key: "getModule",
                    value: function(e) {
                        return this.theme.modules[e]
                    }
                }, {
                    key: "getSelection",
                    value: function() {
                        var e = arguments.length > 0 && void 0 !== arguments[0] && arguments[0];
                        return e && this.focus(), this.update(), this.selection.getRange()[0]
                    }
                }, {
                    key: "getText",
                    value: function() {
                        var e = arguments.length > 0 && void 0 !== arguments[0] ? arguments[0] : 0,
                            t = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : this.getLength() - e,
                            n = k(e, t),
                            i = a(n, 2);
                        return e = i[0], t = i[1], this.editor.getText(e, t)
                    }
                }, {
                    key: "hasFocus",
                    value: function() {
                        return this.selection.hasFocus()
                    }
                }, {
                    key: "insertEmbed",
                    value: function(t, n, i) {
                        var a = this,
                            r = arguments.length > 3 && void 0 !== arguments[3] ? arguments[3] : e.sources.API;
                        return w.call(this, (function() {
                            return a.editor.insertEmbed(t, n, i)
                        }), r, t)
                    }
                }, {
                    key: "insertText",
                    value: function(e, t, n, i, r) {
                        var o, s = this,
                            l = k(e, 0, n, i, r),
                            u = a(l, 4);
                        return e = u[0], o = u[2], r = u[3], w.call(this, (function() {
                            return s.editor.insertText(e, t, o)
                        }), r, e, t.length)
                    }
                }, {
                    key: "isEnabled",
                    value: function() {
                        return !this.container.classList.contains("ql-disabled")
                    }
                }, {
                    key: "off",
                    value: function() {
                        return this.emitter.off.apply(this.emitter, arguments)
                    }
                }, {
                    key: "on",
                    value: function() {
                        return this.emitter.on.apply(this.emitter, arguments)
                    }
                }, {
                    key: "once",
                    value: function() {
                        return this.emitter.once.apply(this.emitter, arguments)
                    }
                }, {
                    key: "pasteHTML",
                    value: function(e, t, n) {
                        this.clipboard.dangerouslyPasteHTML(e, t, n)
                    }
                }, {
                    key: "removeFormat",
                    value: function(e, t, n) {
                        var i = this,
                            r = k(e, t, n),
                            o = a(r, 4);
                        return e = o[0], t = o[1], n = o[3], w.call(this, (function() {
                            return i.editor.removeFormat(e, t)
                        }), n, e)
                    }
                }, {
                    key: "scrollIntoView",
                    value: function() {
                        this.selection.scrollIntoView(this.scrollingContainer)
                    }
                }, {
                    key: "setContents",
                    value: function(e) {
                        var t = this,
                            n = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : l.default.sources.API;
                        return w.call(this, (function() {
                            e = new o.default(e);
                            var n = t.getLength(),
                                i = t.editor.deleteText(0, n),
                                a = t.editor.applyDelta(e),
                                r = a.ops[a.ops.length - 1];
                            return null != r && "string" == typeof r.insert && "\n" === r.insert[r.insert.length - 1] && (t.editor.deleteText(t.getLength() - 1, 1), a.delete(1)), i.compose(a)
                        }), n)
                    }
                }, {
                    key: "setSelection",
                    value: function(t, n, i) {
                        if (null == t) this.selection.setRange(null, n || e.sources.API);
                        else {
                            var r = k(t, n, i),
                                o = a(r, 4);
                            t = o[0], n = o[1], i = o[3], this.selection.setRange(new d.Range(t, n), i), i !== l.default.sources.SILENT && this.selection.scrollIntoView(this.scrollingContainer)
                        }
                    }
                }, {
                    key: "setText",
                    value: function(e) {
                        var t = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : l.default.sources.API,
                            n = (new o.default).insert(e);
                        return this.setContents(n, t)
                    }
                }, {
                    key: "update",
                    value: function() {
                        var e = arguments.length > 0 && void 0 !== arguments[0] ? arguments[0] : l.default.sources.USER,
                            t = this.scroll.update(e);
                        return this.selection.update(e), t
                    }
                }, {
                    key: "updateContents",
                    value: function(e) {
                        var t = this,
                            n = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : l.default.sources.API;
                        return w.call(this, (function() {
                            return e = new o.default(e), t.editor.applyDelta(e, n)
                        }), n, !0)
                    }
                }]), e
            }();

        function x(e, t) {
            if ((t = (0, f.default)(!0, {
                    container: e,
                    modules: {
                        clipboard: !0,
                        keyboard: !0,
                        history: !0
                    }
                }, t)).theme && t.theme !== _.DEFAULTS.theme) {
                if (t.theme = _.import("themes/" + t.theme), null == t.theme) throw new Error("Invalid theme " + t.theme + ". Did you register it?")
            } else t.theme = m.default;
            var n = (0, f.default)(!0, {}, t.theme.DEFAULTS);
            [n, t].forEach((function(e) {
                e.modules = e.modules || {}, Object.keys(e.modules).forEach((function(t) {
                    !0 === e.modules[t] && (e.modules[t] = {})
                }))
            }));
            var i = Object.keys(n.modules).concat(Object.keys(t.modules)).reduce((function(e, t) {
                var n = _.import("modules/" + t);
                return null == n ? b.error("Cannot load " + t + " module. Are you sure you registered it?") : e[t] = n.DEFAULTS || {}, e
            }), {});
            return null != t.modules && t.modules.toolbar && t.modules.toolbar.constructor !== Object && (t.modules.toolbar = {
                container: t.modules.toolbar
            }), t = (0, f.default)(!0, {}, _.DEFAULTS, {
                modules: i
            }, n, t), ["bounds", "container", "scrollingContainer"].forEach((function(e) {
                "string" == typeof t[e] && (t[e] = document.querySelector(t[e]))
            })), t.modules = Object.keys(t.modules).reduce((function(e, n) {
                return t.modules[n] && (e[n] = t.modules[n]), e
            }), {}), t
        }

        function w(e, t, n, i) {
            if (this.options.strict && !this.isEnabled() && t === l.default.sources.USER) return new o.default;
            var a = null == n ? null : this.getSelection(),
                r = this.editor.delta,
                s = e();
            if (null != a && (!0 === n && (n = a.index), null == i ? a = M(a, s, t) : 0 !== i && (a = M(a, n, i, t)), this.setSelection(a, l.default.sources.SILENT)), s.length() > 0) {
                var u, c, d = [l.default.events.TEXT_CHANGE, s, r, t];
                if ((u = this.emitter).emit.apply(u, [l.default.events.EDITOR_CHANGE].concat(d)), t !== l.default.sources.SILENT)(c = this.emitter).emit.apply(c, d)
            }
            return s
        }

        function k(e, t, n, a, r) {
            var o = {};
            return "number" == typeof e.index && "number" == typeof e.length ? "number" != typeof t ? (r = a, a = n, n = t, t = e.length, e = e.index) : (t = e.length, e = e.index) : "number" != typeof t && (r = a, a = n, n = t, t = 0), "object" === (void 0 === n ? "undefined" : i(n)) ? (o = n, r = a) : "string" == typeof n && (null != a ? o[n] = a : r = n), [e, t, o, r = r || l.default.sources.API]
        }

        function M(e, t, n, i) {
            if (null == e) return null;
            var r = void 0,
                s = void 0;
            if (t instanceof o.default) {
                var u = [e.index, e.index + e.length].map((function(e) {
                        return t.transformPosition(e, i !== l.default.sources.USER)
                    })),
                    c = a(u, 2);
                r = c[0], s = c[1]
            } else {
                var h = [e.index, e.index + e.length].map((function(e) {
                        return e < t || e === t && i === l.default.sources.USER ? e : n >= 0 ? e + n : Math.max(t, e + n)
                    })),
                    f = a(h, 2);
                r = f[0], s = f[1]
            }
            return new d.Range(r, s - r)
        }
        _.DEFAULTS = {
            bounds: null,
            formats: null,
            modules: {},
            placeholder: "",
            readOnly: !1,
            scrollingContainer: null,
            strict: !0,
            theme: "default"
        }, _.events = l.default.events, _.sources = l.default.sources, _.version = "1.3.7", _.imports = {
            delta: o.default,
            parchment: c.default,
            "core/module": u.default,
            "core/theme": m.default
        }, t.expandConfig = x, t.overload = k, t.default = _
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            a = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            r = s(n(7)),
            o = s(n(0));

        function s(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }

        function l(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function u(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }
        var c = function(e) {
            function t() {
                return l(this, t), u(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
            }
            return function(e, t) {
                if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                e.prototype = Object.create(t && t.prototype, {
                    constructor: {
                        value: e,
                        enumerable: !1,
                        writable: !0,
                        configurable: !0
                    }
                }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
            }(t, e), i(t, [{
                key: "formatAt",
                value: function(e, n, i, r) {
                    if (t.compare(this.statics.blotName, i) < 0 && o.default.query(i, o.default.Scope.BLOT)) {
                        var s = this.isolate(e, n);
                        r && s.wrap(i, r)
                    } else a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "formatAt", this).call(this, e, n, i, r)
                }
            }, {
                key: "optimize",
                value: function(e) {
                    if (a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "optimize", this).call(this, e), this.parent instanceof t && t.compare(this.statics.blotName, this.parent.statics.blotName) > 0) {
                        var n = this.parent.isolate(this.offset(), this.length());
                        this.moveChildren(n), n.wrap(this)
                    }
                }
            }], [{
                key: "compare",
                value: function(e, n) {
                    var i = t.order.indexOf(e),
                        a = t.order.indexOf(n);
                    return i >= 0 || a >= 0 ? i - a : e === n ? 0 : e < n ? -1 : 1
                }
            }]), t
        }(o.default.Inline);
        c.allowedChildren = [c, o.default.Embed, r.default], c.order = ["cursor", "inline", "underline", "strike", "italic", "bold", "script", "link", "code"], t.default = c
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i, a = n(0);

        function r(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function o(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }
        var s = function(e) {
            function t() {
                return r(this, t), o(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
            }
            return function(e, t) {
                if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                e.prototype = Object.create(t && t.prototype, {
                    constructor: {
                        value: e,
                        enumerable: !1,
                        writable: !0,
                        configurable: !0
                    }
                }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
            }(t, e), t
        }(((i = a) && i.__esModule ? i : {
            default: i
        }).default.Text);
        t.default = s
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            a = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            r = o(n(54));

        function o(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }
        var s = (0, o(n(10)).default)("quill:events");
        ["selectionchange", "mousedown", "mouseup", "click"].forEach((function(e) {
            document.addEventListener(e, (function() {
                for (var e = arguments.length, t = Array(e), n = 0; n < e; n++) t[n] = arguments[n];
                [].slice.call(document.querySelectorAll(".ql-container")).forEach((function(e) {
                    var n;
                    e.__quill && e.__quill.emitter && (n = e.__quill.emitter).handleDOM.apply(n, t)
                }))
            }))
        }));
        var l = function(e) {
            function t() {
                ! function(e, t) {
                    if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
                }(this, t);
                var e = function(e, t) {
                    if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
                    return !t || "object" != typeof t && "function" != typeof t ? e : t
                }(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this));
                return e.listeners = {}, e.on("error", s.error), e
            }
            return function(e, t) {
                if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                e.prototype = Object.create(t && t.prototype, {
                    constructor: {
                        value: e,
                        enumerable: !1,
                        writable: !0,
                        configurable: !0
                    }
                }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
            }(t, e), i(t, [{
                key: "emit",
                value: function() {
                    s.log.apply(s, arguments), a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "emit", this).apply(this, arguments)
                }
            }, {
                key: "handleDOM",
                value: function(e) {
                    for (var t = arguments.length, n = Array(t > 1 ? t - 1 : 0), i = 1; i < t; i++) n[i - 1] = arguments[i];
                    (this.listeners[e.type] || []).forEach((function(t) {
                        var i = t.node,
                            a = t.handler;
                        (e.target === i || i.contains(e.target)) && a.apply(void 0, [e].concat(n))
                    }))
                }
            }, {
                key: "listenDOM",
                value: function(e, t, n) {
                    this.listeners[e] || (this.listeners[e] = []), this.listeners[e].push({
                        node: t,
                        handler: n
                    })
                }
            }]), t
        }(r.default);
        l.events = {
            EDITOR_CHANGE: "editor-change",
            SCROLL_BEFORE_UPDATE: "scroll-before-update",
            SCROLL_OPTIMIZE: "scroll-optimize",
            SCROLL_UPDATE: "scroll-update",
            SELECTION_CHANGE: "selection-change",
            TEXT_CHANGE: "text-change"
        }, l.sources = {
            API: "api",
            SILENT: "silent",
            USER: "user"
        }, t.default = l
    }, function(e, t, n) {
        "use strict";

        function i(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var a = function e(t) {
            var n = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : {};
            i(this, e), this.quill = t, this.options = n
        };
        a.DEFAULTS = {}, t.default = a
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i = ["error", "warn", "log", "info"],
            a = "warn";

        function r(e) {
            if (i.indexOf(e) <= i.indexOf(a)) {
                for (var t, n = arguments.length, r = Array(n > 1 ? n - 1 : 0), o = 1; o < n; o++) r[o - 1] = arguments[o];
                (t = console)[e].apply(t, r)
            }
        }

        function o(e) {
            return i.reduce((function(t, n) {
                return t[n] = r.bind(console, n, e), t
            }), {})
        }
        r.level = o.level = function(e) {
            a = e
        }, t.default = o
    }, function(e, t, n) {
        var i = Array.prototype.slice,
            a = n(52),
            r = n(53),
            o = e.exports = function(e, t, n) {
                return n || (n = {}), e === t || (e instanceof Date && t instanceof Date ? e.getTime() === t.getTime() : !e || !t || "object" != typeof e && "object" != typeof t ? n.strict ? e === t : e == t : function(e, t, n) {
                    var u, c;
                    if (s(e) || s(t)) return !1;
                    if (e.prototype !== t.prototype) return !1;
                    if (r(e)) return !!r(t) && (e = i.call(e), t = i.call(t), o(e, t, n));
                    if (l(e)) {
                        if (!l(t)) return !1;
                        if (e.length !== t.length) return !1;
                        for (u = 0; u < e.length; u++)
                            if (e[u] !== t[u]) return !1;
                        return !0
                    }
                    try {
                        var d = a(e),
                            h = a(t)
                    } catch (e) {
                        return !1
                    }
                    if (d.length != h.length) return !1;
                    for (d.sort(), h.sort(), u = d.length - 1; u >= 0; u--)
                        if (d[u] != h[u]) return !1;
                    for (u = d.length - 1; u >= 0; u--)
                        if (c = d[u], !o(e[c], t[c], n)) return !1;
                    return typeof e == typeof t
                }(e, t, n))
            };

        function s(e) {
            return null == e
        }

        function l(e) {
            return !(!e || "object" != typeof e || "number" != typeof e.length) && ("function" == typeof e.copy && "function" == typeof e.slice && !(e.length > 0 && "number" != typeof e[0]))
        }
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i = n(1),
            a = function() {
                function e(e, t, n) {
                    void 0 === n && (n = {}), this.attrName = e, this.keyName = t;
                    var a = i.Scope.TYPE & i.Scope.ATTRIBUTE;
                    null != n.scope ? this.scope = n.scope & i.Scope.LEVEL | a : this.scope = i.Scope.ATTRIBUTE, null != n.whitelist && (this.whitelist = n.whitelist)
                }
                return e.keys = function(e) {
                    return [].map.call(e.attributes, (function(e) {
                        return e.name
                    }))
                }, e.prototype.add = function(e, t) {
                    return !!this.canAdd(e, t) && (e.setAttribute(this.keyName, t), !0)
                }, e.prototype.canAdd = function(e, t) {
                    return null != i.query(e, i.Scope.BLOT & (this.scope | i.Scope.TYPE)) && (null == this.whitelist || ("string" == typeof t ? this.whitelist.indexOf(t.replace(/["']/g, "")) > -1 : this.whitelist.indexOf(t) > -1))
                }, e.prototype.remove = function(e) {
                    e.removeAttribute(this.keyName)
                }, e.prototype.value = function(e) {
                    var t = e.getAttribute(this.keyName);
                    return this.canAdd(e, t) && t ? t : ""
                }, e
            }();
        t.default = a
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.default = t.Code = void 0;
        var i = function(e, t) {
                if (Array.isArray(e)) return e;
                if (Symbol.iterator in Object(e)) return function(e, t) {
                    var n = [],
                        i = !0,
                        a = !1,
                        r = void 0;
                    try {
                        for (var o, s = e[Symbol.iterator](); !(i = (o = s.next()).done) && (n.push(o.value), !t || n.length !== t); i = !0);
                    } catch (e) {
                        a = !0, r = e
                    } finally {
                        try {
                            !i && s.return && s.return()
                        } finally {
                            if (a) throw r
                        }
                    }
                    return n
                }(e, t);
                throw new TypeError("Invalid attempt to destructure non-iterable instance")
            },
            a = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            r = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            o = d(n(2)),
            s = d(n(0)),
            l = d(n(4)),
            u = d(n(6)),
            c = d(n(7));

        function d(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }

        function h(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function f(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }

        function p(e, t) {
            if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
            e.prototype = Object.create(t && t.prototype, {
                constructor: {
                    value: e,
                    enumerable: !1,
                    writable: !0,
                    configurable: !0
                }
            }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
        }
        var m = function(e) {
            function t() {
                return h(this, t), f(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
            }
            return p(t, e), t
        }(u.default);
        m.blotName = "code", m.tagName = "CODE";
        var g = function(e) {
            function t() {
                return h(this, t), f(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
            }
            return p(t, e), a(t, [{
                key: "delta",
                value: function() {
                    var e = this,
                        t = this.domNode.textContent;
                    return t.endsWith("\n") && (t = t.slice(0, -1)), t.split("\n").reduce((function(t, n) {
                        return t.insert(n).insert("\n", e.formats())
                    }), new o.default)
                }
            }, {
                key: "format",
                value: function(e, n) {
                    if (e !== this.statics.blotName || !n) {
                        var a = this.descendant(c.default, this.length() - 1),
                            o = i(a, 1)[0];
                        null != o && o.deleteAt(o.length() - 1, 1), r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "format", this).call(this, e, n)
                    }
                }
            }, {
                key: "formatAt",
                value: function(e, n, i, a) {
                    if (0 !== n && null != s.default.query(i, s.default.Scope.BLOCK) && (i !== this.statics.blotName || a !== this.statics.formats(this.domNode))) {
                        var r = this.newlineIndex(e);
                        if (!(r < 0 || r >= e + n)) {
                            var o = this.newlineIndex(e, !0) + 1,
                                l = r - o + 1,
                                u = this.isolate(o, l),
                                c = u.next;
                            u.format(i, a), c instanceof t && c.formatAt(0, e - o + n - l, i, a)
                        }
                    }
                }
            }, {
                key: "insertAt",
                value: function(e, t, n) {
                    if (null == n) {
                        var a = this.descendant(c.default, e),
                            r = i(a, 2),
                            o = r[0],
                            s = r[1];
                        o.insertAt(s, t)
                    }
                }
            }, {
                key: "length",
                value: function() {
                    var e = this.domNode.textContent.length;
                    return this.domNode.textContent.endsWith("\n") ? e : e + 1
                }
            }, {
                key: "newlineIndex",
                value: function(e) {
                    var t = arguments.length > 1 && void 0 !== arguments[1] && arguments[1];
                    if (t) return this.domNode.textContent.slice(0, e).lastIndexOf("\n");
                    var n = this.domNode.textContent.slice(e).indexOf("\n");
                    return n > -1 ? e + n : -1
                }
            }, {
                key: "optimize",
                value: function(e) {
                    this.domNode.textContent.endsWith("\n") || this.appendChild(s.default.create("text", "\n")), r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "optimize", this).call(this, e);
                    var n = this.next;
                    null != n && n.prev === this && n.statics.blotName === this.statics.blotName && this.statics.formats(this.domNode) === n.statics.formats(n.domNode) && (n.optimize(e), n.moveChildren(this), n.remove())
                }
            }, {
                key: "replace",
                value: function(e) {
                    r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "replace", this).call(this, e), [].slice.call(this.domNode.querySelectorAll("*")).forEach((function(e) {
                        var t = s.default.find(e);
                        null == t ? e.parentNode.removeChild(e) : t instanceof s.default.Embed ? t.remove() : t.unwrap()
                    }))
                }
            }], [{
                key: "create",
                value: function(e) {
                    var n = r(t.__proto__ || Object.getPrototypeOf(t), "create", this).call(this, e);
                    return n.setAttribute("spellcheck", !1), n
                }
            }, {
                key: "formats",
                value: function() {
                    return !0
                }
            }]), t
        }(l.default);
        g.blotName = "code-block", g.tagName = "PRE", g.TAB = "  ", t.Code = m, t.default = g
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i = "function" == typeof Symbol && "symbol" == typeof Symbol.iterator ? function(e) {
                return typeof e
            } : function(e) {
                return e && "function" == typeof Symbol && e.constructor === Symbol && e !== Symbol.prototype ? "symbol" : typeof e
            },
            a = function(e, t) {
                if (Array.isArray(e)) return e;
                if (Symbol.iterator in Object(e)) return function(e, t) {
                    var n = [],
                        i = !0,
                        a = !1,
                        r = void 0;
                    try {
                        for (var o, s = e[Symbol.iterator](); !(i = (o = s.next()).done) && (n.push(o.value), !t || n.length !== t); i = !0);
                    } catch (e) {
                        a = !0, r = e
                    } finally {
                        try {
                            !i && s.return && s.return()
                        } finally {
                            if (a) throw r
                        }
                    }
                    return n
                }(e, t);
                throw new TypeError("Invalid attempt to destructure non-iterable instance")
            },
            r = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            o = v(n(2)),
            s = v(n(20)),
            l = v(n(0)),
            u = v(n(13)),
            c = v(n(24)),
            d = n(4),
            h = v(d),
            f = v(n(16)),
            p = v(n(21)),
            m = v(n(11)),
            g = v(n(3));

        function v(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }
        var y = /^[ -~]*$/,
            b = function() {
                function e(t) {
                    ! function(e, t) {
                        if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
                    }(this, e), this.scroll = t, this.delta = this.getDelta()
                }
                return r(e, [{
                    key: "applyDelta",
                    value: function(e) {
                        var t = this,
                            n = !1;
                        this.scroll.update();
                        var r = this.scroll.length();
                        return this.scroll.batchStart(), (e = function(e) {
                            return e.reduce((function(e, t) {
                                if (1 === t.insert) {
                                    var n = (0, p.default)(t.attributes);
                                    return delete n.image, e.insert({
                                        image: t.attributes.image
                                    }, n)
                                }
                                if (null == t.attributes || !0 !== t.attributes.list && !0 !== t.attributes.bullet || ((t = (0, p.default)(t)).attributes.list ? t.attributes.list = "ordered" : (t.attributes.list = "bullet", delete t.attributes.bullet)), "string" == typeof t.insert) {
                                    var i = t.insert.replace(/\r\n/g, "\n").replace(/\r/g, "\n");
                                    return e.insert(i, t.attributes)
                                }
                                return e.push(t)
                            }), new o.default)
                        }(e)).reduce((function(e, o) {
                            var u = o.retain || o.delete || o.insert.length || 1,
                                c = o.attributes || {};
                            if (null != o.insert) {
                                if ("string" == typeof o.insert) {
                                    var f = o.insert;
                                    f.endsWith("\n") && n && (n = !1, f = f.slice(0, -1)), e >= r && !f.endsWith("\n") && (n = !0), t.scroll.insertAt(e, f);
                                    var p = t.scroll.line(e),
                                        m = a(p, 2),
                                        v = m[0],
                                        y = m[1],
                                        b = (0, g.default)({}, (0, d.bubbleFormats)(v));
                                    if (v instanceof h.default) {
                                        var _ = v.descendant(l.default.Leaf, y),
                                            x = a(_, 1)[0];
                                        b = (0, g.default)(b, (0, d.bubbleFormats)(x))
                                    }
                                    c = s.default.attributes.diff(b, c) || {}
                                } else if ("object" === i(o.insert)) {
                                    var w = Object.keys(o.insert)[0];
                                    if (null == w) return e;
                                    t.scroll.insertAt(e, w, o.insert[w])
                                }
                                r += u
                            }
                            return Object.keys(c).forEach((function(n) {
                                t.scroll.formatAt(e, u, n, c[n])
                            })), e + u
                        }), 0), e.reduce((function(e, n) {
                            return "number" == typeof n.delete ? (t.scroll.deleteAt(e, n.delete), e) : e + (n.retain || n.insert.length || 1)
                        }), 0), this.scroll.batchEnd(), this.update(e)
                    }
                }, {
                    key: "deleteText",
                    value: function(e, t) {
                        return this.scroll.deleteAt(e, t), this.update((new o.default).retain(e).delete(t))
                    }
                }, {
                    key: "formatLine",
                    value: function(e, t) {
                        var n = this,
                            i = arguments.length > 2 && void 0 !== arguments[2] ? arguments[2] : {};
                        return this.scroll.update(), Object.keys(i).forEach((function(a) {
                            if (null == n.scroll.whitelist || n.scroll.whitelist[a]) {
                                var r = n.scroll.lines(e, Math.max(t, 1)),
                                    o = t;
                                r.forEach((function(t) {
                                    var r = t.length();
                                    if (t instanceof u.default) {
                                        var s = e - t.offset(n.scroll),
                                            l = t.newlineIndex(s + o) - s + 1;
                                        t.formatAt(s, l, a, i[a])
                                    } else t.format(a, i[a]);
                                    o -= r
                                }))
                            }
                        })), this.scroll.optimize(), this.update((new o.default).retain(e).retain(t, (0, p.default)(i)))
                    }
                }, {
                    key: "formatText",
                    value: function(e, t) {
                        var n = this,
                            i = arguments.length > 2 && void 0 !== arguments[2] ? arguments[2] : {};
                        return Object.keys(i).forEach((function(a) {
                            n.scroll.formatAt(e, t, a, i[a])
                        })), this.update((new o.default).retain(e).retain(t, (0, p.default)(i)))
                    }
                }, {
                    key: "getContents",
                    value: function(e, t) {
                        return this.delta.slice(e, e + t)
                    }
                }, {
                    key: "getDelta",
                    value: function() {
                        return this.scroll.lines().reduce((function(e, t) {
                            return e.concat(t.delta())
                        }), new o.default)
                    }
                }, {
                    key: "getFormat",
                    value: function(e) {
                        var t = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : 0,
                            n = [],
                            i = [];
                        0 === t ? this.scroll.path(e).forEach((function(e) {
                            var t = a(e, 1)[0];
                            t instanceof h.default ? n.push(t) : t instanceof l.default.Leaf && i.push(t)
                        })) : (n = this.scroll.lines(e, t), i = this.scroll.descendants(l.default.Leaf, e, t));
                        var r = [n, i].map((function(e) {
                            if (0 === e.length) return {};
                            for (var t = (0, d.bubbleFormats)(e.shift()); Object.keys(t).length > 0;) {
                                var n = e.shift();
                                if (null == n) return t;
                                t = _((0, d.bubbleFormats)(n), t)
                            }
                            return t
                        }));
                        return g.default.apply(g.default, r)
                    }
                }, {
                    key: "getText",
                    value: function(e, t) {
                        return this.getContents(e, t).filter((function(e) {
                            return "string" == typeof e.insert
                        })).map((function(e) {
                            return e.insert
                        })).join("")
                    }
                }, {
                    key: "insertEmbed",
                    value: function(e, t, n) {
                        return this.scroll.insertAt(e, t, n), this.update((new o.default).retain(e).insert(function(e, t, n) {
                            return t in e ? Object.defineProperty(e, t, {
                                value: n,
                                enumerable: !0,
                                configurable: !0,
                                writable: !0
                            }) : e[t] = n, e
                        }({}, t, n)))
                    }
                }, {
                    key: "insertText",
                    value: function(e, t) {
                        var n = this,
                            i = arguments.length > 2 && void 0 !== arguments[2] ? arguments[2] : {};
                        return t = t.replace(/\r\n/g, "\n").replace(/\r/g, "\n"), this.scroll.insertAt(e, t), Object.keys(i).forEach((function(a) {
                            n.scroll.formatAt(e, t.length, a, i[a])
                        })), this.update((new o.default).retain(e).insert(t, (0, p.default)(i)))
                    }
                }, {
                    key: "isBlank",
                    value: function() {
                        if (0 == this.scroll.children.length) return !0;
                        if (this.scroll.children.length > 1) return !1;
                        var e = this.scroll.children.head;
                        return e.statics.blotName === h.default.blotName && (!(e.children.length > 1) && e.children.head instanceof f.default)
                    }
                }, {
                    key: "removeFormat",
                    value: function(e, t) {
                        var n = this.getText(e, t),
                            i = this.scroll.line(e + t),
                            r = a(i, 2),
                            s = r[0],
                            l = r[1],
                            c = 0,
                            d = new o.default;
                        null != s && (c = s instanceof u.default ? s.newlineIndex(l) - l + 1 : s.length() - l, d = s.delta().slice(l, l + c - 1).insert("\n"));
                        var h = this.getContents(e, t + c).diff((new o.default).insert(n).concat(d)),
                            f = (new o.default).retain(e).concat(h);
                        return this.applyDelta(f)
                    }
                }, {
                    key: "update",
                    value: function(e) {
                        var t = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : [],
                            n = arguments.length > 2 && void 0 !== arguments[2] ? arguments[2] : void 0,
                            i = this.delta;
                        if (1 === t.length && "characterData" === t[0].type && t[0].target.data.match(y) && l.default.find(t[0].target)) {
                            var a = l.default.find(t[0].target),
                                r = (0, d.bubbleFormats)(a),
                                s = a.offset(this.scroll),
                                u = t[0].oldValue.replace(c.default.CONTENTS, ""),
                                h = (new o.default).insert(u),
                                f = (new o.default).insert(a.value()),
                                p = (new o.default).retain(s).concat(h.diff(f, n));
                            e = p.reduce((function(e, t) {
                                return t.insert ? e.insert(t.insert, r) : e.push(t)
                            }), new o.default), this.delta = i.compose(e)
                        } else this.delta = this.getDelta(), e && (0, m.default)(i.compose(e), this.delta) || (e = i.diff(this.delta, n));
                        return e
                    }
                }]), e
            }();

        function _(e, t) {
            return Object.keys(t).reduce((function(n, i) {
                return null == e[i] || (t[i] === e[i] ? n[i] = t[i] : Array.isArray(t[i]) ? t[i].indexOf(e[i]) < 0 && (n[i] = t[i].concat([e[i]])) : n[i] = [t[i], e[i]]), n
            }), {})
        }
        t.default = b
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.default = t.Range = void 0;
        var i = function(e, t) {
                if (Array.isArray(e)) return e;
                if (Symbol.iterator in Object(e)) return function(e, t) {
                    var n = [],
                        i = !0,
                        a = !1,
                        r = void 0;
                    try {
                        for (var o, s = e[Symbol.iterator](); !(i = (o = s.next()).done) && (n.push(o.value), !t || n.length !== t); i = !0);
                    } catch (e) {
                        a = !0, r = e
                    } finally {
                        try {
                            !i && s.return && s.return()
                        } finally {
                            if (a) throw r
                        }
                    }
                    return n
                }(e, t);
                throw new TypeError("Invalid attempt to destructure non-iterable instance")
            },
            a = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            r = u(n(0)),
            o = u(n(21)),
            s = u(n(11)),
            l = u(n(8));

        function u(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }

        function c(e) {
            if (Array.isArray(e)) {
                for (var t = 0, n = Array(e.length); t < e.length; t++) n[t] = e[t];
                return n
            }
            return Array.from(e)
        }

        function d(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }
        var h = (0, u(n(10)).default)("quill:selection"),
            f = function e(t) {
                var n = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : 0;
                d(this, e), this.index = t, this.length = n
            },
            p = function() {
                function e(t, n) {
                    var i = this;
                    d(this, e), this.emitter = n, this.scroll = t, this.composing = !1, this.mouseDown = !1, this.root = this.scroll.domNode, this.cursor = r.default.create("cursor", this), this.lastRange = this.savedRange = new f(0, 0), this.handleComposition(), this.handleDragging(), this.emitter.listenDOM("selectionchange", document, (function() {
                        i.mouseDown || setTimeout(i.update.bind(i, l.default.sources.USER), 1)
                    })), this.emitter.on(l.default.events.EDITOR_CHANGE, (function(e, t) {
                        e === l.default.events.TEXT_CHANGE && t.length() > 0 && i.update(l.default.sources.SILENT)
                    })), this.emitter.on(l.default.events.SCROLL_BEFORE_UPDATE, (function() {
                        if (i.hasFocus()) {
                            var e = i.getNativeRange();
                            null != e && e.start.node !== i.cursor.textNode && i.emitter.once(l.default.events.SCROLL_UPDATE, (function() {
                                try {
                                    i.setNativeRange(e.start.node, e.start.offset, e.end.node, e.end.offset)
                                } catch (e) {}
                            }))
                        }
                    })), this.emitter.on(l.default.events.SCROLL_OPTIMIZE, (function(e, t) {
                        if (t.range) {
                            var n = t.range,
                                a = n.startNode,
                                r = n.startOffset,
                                o = n.endNode,
                                s = n.endOffset;
                            i.setNativeRange(a, r, o, s)
                        }
                    })), this.update(l.default.sources.SILENT)
                }
                return a(e, [{
                    key: "handleComposition",
                    value: function() {
                        var e = this;
                        this.root.addEventListener("compositionstart", (function() {
                            e.composing = !0
                        })), this.root.addEventListener("compositionend", (function() {
                            if (e.composing = !1, e.cursor.parent) {
                                var t = e.cursor.restore();
                                if (!t) return;
                                setTimeout((function() {
                                    e.setNativeRange(t.startNode, t.startOffset, t.endNode, t.endOffset)
                                }), 1)
                            }
                        }))
                    }
                }, {
                    key: "handleDragging",
                    value: function() {
                        var e = this;
                        this.emitter.listenDOM("mousedown", document.body, (function() {
                            e.mouseDown = !0
                        })), this.emitter.listenDOM("mouseup", document.body, (function() {
                            e.mouseDown = !1, e.update(l.default.sources.USER)
                        }))
                    }
                }, {
                    key: "focus",
                    value: function() {
                        this.hasFocus() || (this.root.focus(), this.setRange(this.savedRange))
                    }
                }, {
                    key: "format",
                    value: function(e, t) {
                        if (null == this.scroll.whitelist || this.scroll.whitelist[e]) {
                            this.scroll.update();
                            var n = this.getNativeRange();
                            if (null != n && n.native.collapsed && !r.default.query(e, r.default.Scope.BLOCK)) {
                                if (n.start.node !== this.cursor.textNode) {
                                    var i = r.default.find(n.start.node, !1);
                                    if (null == i) return;
                                    if (i instanceof r.default.Leaf) {
                                        var a = i.split(n.start.offset);
                                        i.parent.insertBefore(this.cursor, a)
                                    } else i.insertBefore(this.cursor, n.start.node);
                                    this.cursor.attach()
                                }
                                this.cursor.format(e, t), this.scroll.optimize(), this.setNativeRange(this.cursor.textNode, this.cursor.textNode.data.length), this.update()
                            }
                        }
                    }
                }, {
                    key: "getBounds",
                    value: function(e) {
                        var t = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : 0,
                            n = this.scroll.length();
                        e = Math.min(e, n - 1), t = Math.min(e + t, n - 1) - e;
                        var a = void 0,
                            r = this.scroll.leaf(e),
                            o = i(r, 2),
                            s = o[0],
                            l = o[1];
                        if (null == s) return null;
                        var u = s.position(l, !0),
                            c = i(u, 2);
                        a = c[0], l = c[1];
                        var d = document.createRange();
                        if (t > 0) {
                            d.setStart(a, l);
                            var h = this.scroll.leaf(e + t),
                                f = i(h, 2);
                            if (s = f[0], l = f[1], null == s) return null;
                            var p = s.position(l, !0),
                                m = i(p, 2);
                            return a = m[0], l = m[1], d.setEnd(a, l), d.getBoundingClientRect()
                        }
                        var g = "left",
                            v = void 0;
                        return a instanceof Text ? (l < a.data.length ? (d.setStart(a, l), d.setEnd(a, l + 1)) : (d.setStart(a, l - 1), d.setEnd(a, l), g = "right"), v = d.getBoundingClientRect()) : (v = s.domNode.getBoundingClientRect(), l > 0 && (g = "right")), {
                            bottom: v.top + v.height,
                            height: v.height,
                            left: v[g],
                            right: v[g],
                            top: v.top,
                            width: 0
                        }
                    }
                }, {
                    key: "getNativeRange",
                    value: function() {
                        var e = document.getSelection();
                        if (null == e || e.rangeCount <= 0) return null;
                        var t = e.getRangeAt(0);
                        if (null == t) return null;
                        var n = this.normalizeNative(t);
                        return h.info("getNativeRange", n), n
                    }
                }, {
                    key: "getRange",
                    value: function() {
                        var e = this.getNativeRange();
                        return null == e ? [null, null] : [this.normalizedToRange(e), e]
                    }
                }, {
                    key: "hasFocus",
                    value: function() {
                        return document.activeElement === this.root
                    }
                }, {
                    key: "normalizedToRange",
                    value: function(e) {
                        var t = this,
                            n = [
                                [e.start.node, e.start.offset]
                            ];
                        e.native.collapsed || n.push([e.end.node, e.end.offset]);
                        var a = n.map((function(e) {
                                var n = i(e, 2),
                                    a = n[0],
                                    o = n[1],
                                    s = r.default.find(a, !0),
                                    l = s.offset(t.scroll);
                                return 0 === o ? l : s instanceof r.default.Container ? l + s.length() : l + s.index(a, o)
                            })),
                            o = Math.min(Math.max.apply(Math, c(a)), this.scroll.length() - 1),
                            s = Math.min.apply(Math, [o].concat(c(a)));
                        return new f(s, o - s)
                    }
                }, {
                    key: "normalizeNative",
                    value: function(e) {
                        if (!m(this.root, e.startContainer) || !e.collapsed && !m(this.root, e.endContainer)) return null;
                        var t = {
                            start: {
                                node: e.startContainer,
                                offset: e.startOffset
                            },
                            end: {
                                node: e.endContainer,
                                offset: e.endOffset
                            },
                            native: e
                        };
                        return [t.start, t.end].forEach((function(e) {
                            for (var t = e.node, n = e.offset; !(t instanceof Text) && t.childNodes.length > 0;)
                                if (t.childNodes.length > n) t = t.childNodes[n], n = 0;
                                else {
                                    if (t.childNodes.length !== n) break;
                                    n = (t = t.lastChild) instanceof Text ? t.data.length : t.childNodes.length + 1
                                } e.node = t, e.offset = n
                        })), t
                    }
                }, {
                    key: "rangeToNative",
                    value: function(e) {
                        var t = this,
                            n = e.collapsed ? [e.index] : [e.index, e.index + e.length],
                            a = [],
                            r = this.scroll.length();
                        return n.forEach((function(e, n) {
                            e = Math.min(r - 1, e);
                            var o, s = t.scroll.leaf(e),
                                l = i(s, 2),
                                u = l[0],
                                c = l[1],
                                d = u.position(c, 0 !== n),
                                h = i(d, 2);
                            o = h[0], c = h[1], a.push(o, c)
                        })), a.length < 2 && (a = a.concat(a)), a
                    }
                }, {
                    key: "scrollIntoView",
                    value: function(e) {
                        var t = this.lastRange;
                        if (null != t) {
                            var n = this.getBounds(t.index, t.length);
                            if (null != n) {
                                var a = this.scroll.length() - 1,
                                    r = this.scroll.line(Math.min(t.index, a)),
                                    o = i(r, 1)[0],
                                    s = o;
                                if (t.length > 0) {
                                    var l = this.scroll.line(Math.min(t.index + t.length, a));
                                    s = i(l, 1)[0]
                                }
                                if (null != o && null != s) {
                                    var u = e.getBoundingClientRect();
                                    n.top < u.top ? e.scrollTop -= u.top - n.top : n.bottom > u.bottom && (e.scrollTop += n.bottom - u.bottom)
                                }
                            }
                        }
                    }
                }, {
                    key: "setNativeRange",
                    value: function(e, t) {
                        var n = arguments.length > 2 && void 0 !== arguments[2] ? arguments[2] : e,
                            i = arguments.length > 3 && void 0 !== arguments[3] ? arguments[3] : t,
                            a = arguments.length > 4 && void 0 !== arguments[4] && arguments[4];
                        if (h.info("setNativeRange", e, t, n, i), null == e || null != this.root.parentNode && null != e.parentNode && null != n.parentNode) {
                            var r = document.getSelection();
                            if (null != r)
                                if (null != e) {
                                    this.hasFocus() || this.root.focus();
                                    var o = (this.getNativeRange() || {}).native;
                                    if (null == o || a || e !== o.startContainer || t !== o.startOffset || n !== o.endContainer || i !== o.endOffset) {
                                        "BR" == e.tagName && (t = [].indexOf.call(e.parentNode.childNodes, e), e = e.parentNode), "BR" == n.tagName && (i = [].indexOf.call(n.parentNode.childNodes, n), n = n.parentNode);
                                        var s = document.createRange();
                                        s.setStart(e, t), s.setEnd(n, i), r.removeAllRanges(), r.addRange(s)
                                    }
                                } else r.removeAllRanges(), this.root.blur(), document.body.focus()
                        }
                    }
                }, {
                    key: "setRange",
                    value: function(e) {
                        var t = arguments.length > 1 && void 0 !== arguments[1] && arguments[1],
                            n = arguments.length > 2 && void 0 !== arguments[2] ? arguments[2] : l.default.sources.API;
                        if ("string" == typeof t && (n = t, t = !1), h.info("setRange", e), null != e) {
                            var i = this.rangeToNative(e);
                            this.setNativeRange.apply(this, c(i).concat([t]))
                        } else this.setNativeRange(null);
                        this.update(n)
                    }
                }, {
                    key: "update",
                    value: function() {
                        var e = arguments.length > 0 && void 0 !== arguments[0] ? arguments[0] : l.default.sources.USER,
                            t = this.lastRange,
                            n = this.getRange(),
                            a = i(n, 2),
                            r = a[0],
                            u = a[1];
                        if (this.lastRange = r, null != this.lastRange && (this.savedRange = this.lastRange), !(0, s.default)(t, this.lastRange)) {
                            var c;
                            !this.composing && null != u && u.native.collapsed && u.start.node !== this.cursor.textNode && this.cursor.restore();
                            var d, h = [l.default.events.SELECTION_CHANGE, (0, o.default)(this.lastRange), (0, o.default)(t), e];
                            if ((c = this.emitter).emit.apply(c, [l.default.events.EDITOR_CHANGE].concat(h)), e !== l.default.sources.SILENT)(d = this.emitter).emit.apply(d, h)
                        }
                    }
                }]), e
            }();

        function m(e, t) {
            try {
                t.parentNode
            } catch (e) {
                return !1
            }
            return t instanceof Text && (t = t.parentNode), e.contains(t)
        }
        t.Range = f, t.default = p
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i, a = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            r = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            o = n(0);

        function s(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function l(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }
        var u = function(e) {
            function t() {
                return s(this, t), l(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
            }
            return function(e, t) {
                if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                e.prototype = Object.create(t && t.prototype, {
                    constructor: {
                        value: e,
                        enumerable: !1,
                        writable: !0,
                        configurable: !0
                    }
                }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
            }(t, e), a(t, [{
                key: "insertInto",
                value: function(e, n) {
                    0 === e.children.length ? r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "insertInto", this).call(this, e, n) : this.remove()
                }
            }, {
                key: "length",
                value: function() {
                    return 0
                }
            }, {
                key: "value",
                value: function() {
                    return ""
                }
            }], [{
                key: "value",
                value: function() {}
            }]), t
        }(((i = o) && i.__esModule ? i : {
            default: i
        }).default.Embed);
        u.blotName = "break", u.tagName = "BR", t.default = u
    }, function(e, t, n) {
        "use strict";
        var i, a = this && this.__extends || (i = Object.setPrototypeOf || {
                __proto__: []
            }
            instanceof Array && function(e, t) {
                e.__proto__ = t
            } || function(e, t) {
                for (var n in t) t.hasOwnProperty(n) && (e[n] = t[n])
            },
            function(e, t) {
                function n() {
                    this.constructor = e
                }
                i(e, t), e.prototype = null === t ? Object.create(t) : (n.prototype = t.prototype, new n)
            });
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var r = n(44),
            o = n(30),
            s = n(1),
            l = function(e) {
                function t(t) {
                    var n = e.call(this, t) || this;
                    return n.build(), n
                }
                return a(t, e), t.prototype.appendChild = function(e) {
                    this.insertBefore(e)
                }, t.prototype.attach = function() {
                    e.prototype.attach.call(this), this.children.forEach((function(e) {
                        e.attach()
                    }))
                }, t.prototype.build = function() {
                    var e = this;
                    this.children = new r.default, [].slice.call(this.domNode.childNodes).reverse().forEach((function(t) {
                        try {
                            var n = u(t);
                            e.insertBefore(n, e.children.head || void 0)
                        } catch (e) {
                            if (e instanceof s.ParchmentError) return;
                            throw e
                        }
                    }))
                }, t.prototype.deleteAt = function(e, t) {
                    if (0 === e && t === this.length()) return this.remove();
                    this.children.forEachAt(e, t, (function(e, t, n) {
                        e.deleteAt(t, n)
                    }))
                }, t.prototype.descendant = function(e, n) {
                    var i = this.children.find(n),
                        a = i[0],
                        r = i[1];
                    return null == e.blotName && e(a) || null != e.blotName && a instanceof e ? [a, r] : a instanceof t ? a.descendant(e, r) : [null, -1]
                }, t.prototype.descendants = function(e, n, i) {
                    void 0 === n && (n = 0), void 0 === i && (i = Number.MAX_VALUE);
                    var a = [],
                        r = i;
                    return this.children.forEachAt(n, i, (function(n, i, o) {
                        (null == e.blotName && e(n) || null != e.blotName && n instanceof e) && a.push(n), n instanceof t && (a = a.concat(n.descendants(e, i, r))), r -= o
                    })), a
                }, t.prototype.detach = function() {
                    this.children.forEach((function(e) {
                        e.detach()
                    })), e.prototype.detach.call(this)
                }, t.prototype.formatAt = function(e, t, n, i) {
                    this.children.forEachAt(e, t, (function(e, t, a) {
                        e.formatAt(t, a, n, i)
                    }))
                }, t.prototype.insertAt = function(e, t, n) {
                    var i = this.children.find(e),
                        a = i[0],
                        r = i[1];
                    if (a) a.insertAt(r, t, n);
                    else {
                        var o = null == n ? s.create("text", t) : s.create(t, n);
                        this.appendChild(o)
                    }
                }, t.prototype.insertBefore = function(e, t) {
                    if (null != this.statics.allowedChildren && !this.statics.allowedChildren.some((function(t) {
                            return e instanceof t
                        }))) throw new s.ParchmentError("Cannot insert " + e.statics.blotName + " into " + this.statics.blotName);
                    e.insertInto(this, t)
                }, t.prototype.length = function() {
                    return this.children.reduce((function(e, t) {
                        return e + t.length()
                    }), 0)
                }, t.prototype.moveChildren = function(e, t) {
                    this.children.forEach((function(n) {
                        e.insertBefore(n, t)
                    }))
                }, t.prototype.optimize = function(t) {
                    if (e.prototype.optimize.call(this, t), 0 === this.children.length)
                        if (null != this.statics.defaultChild) {
                            var n = s.create(this.statics.defaultChild);
                            this.appendChild(n), n.optimize(t)
                        } else this.remove()
                }, t.prototype.path = function(e, n) {
                    void 0 === n && (n = !1);
                    var i = this.children.find(e, n),
                        a = i[0],
                        r = i[1],
                        o = [
                            [this, e]
                        ];
                    return a instanceof t ? o.concat(a.path(r, n)) : (null != a && o.push([a, r]), o)
                }, t.prototype.removeChild = function(e) {
                    this.children.remove(e)
                }, t.prototype.replace = function(n) {
                    n instanceof t && n.moveChildren(this), e.prototype.replace.call(this, n)
                }, t.prototype.split = function(e, t) {
                    if (void 0 === t && (t = !1), !t) {
                        if (0 === e) return this;
                        if (e === this.length()) return this.next
                    }
                    var n = this.clone();
                    return this.parent.insertBefore(n, this.next), this.children.forEachAt(e, this.length(), (function(e, i, a) {
                        e = e.split(i, t), n.appendChild(e)
                    })), n
                }, t.prototype.unwrap = function() {
                    this.moveChildren(this.parent, this.next), this.remove()
                }, t.prototype.update = function(e, t) {
                    var n = this,
                        i = [],
                        a = [];
                    e.forEach((function(e) {
                        e.target === n.domNode && "childList" === e.type && (i.push.apply(i, e.addedNodes), a.push.apply(a, e.removedNodes))
                    })), a.forEach((function(e) {
                        if (!(null != e.parentNode && "IFRAME" !== e.tagName && document.body.compareDocumentPosition(e) & Node.DOCUMENT_POSITION_CONTAINED_BY)) {
                            var t = s.find(e);
                            null != t && (null != t.domNode.parentNode && t.domNode.parentNode !== n.domNode || t.detach())
                        }
                    })), i.filter((function(e) {
                        return e.parentNode == n.domNode
                    })).sort((function(e, t) {
                        return e === t ? 0 : e.compareDocumentPosition(t) & Node.DOCUMENT_POSITION_FOLLOWING ? 1 : -1
                    })).forEach((function(e) {
                        var t = null;
                        null != e.nextSibling && (t = s.find(e.nextSibling));
                        var i = u(e);
                        i.next == t && null != i.next || (null != i.parent && i.parent.removeChild(n), n.insertBefore(i, t || void 0))
                    }))
                }, t
            }(o.default);

        function u(e) {
            var t = s.find(e);
            if (null == t) try {
                t = s.create(e)
            } catch (n) {
                t = s.create(s.Scope.INLINE), [].slice.call(e.childNodes).forEach((function(e) {
                    t.domNode.appendChild(e)
                })), e.parentNode && e.parentNode.replaceChild(t.domNode, e), t.attach()
            }
            return t
        }
        t.default = l
    }, function(e, t, n) {
        "use strict";
        var i, a = this && this.__extends || (i = Object.setPrototypeOf || {
                __proto__: []
            }
            instanceof Array && function(e, t) {
                e.__proto__ = t
            } || function(e, t) {
                for (var n in t) t.hasOwnProperty(n) && (e[n] = t[n])
            },
            function(e, t) {
                function n() {
                    this.constructor = e
                }
                i(e, t), e.prototype = null === t ? Object.create(t) : (n.prototype = t.prototype, new n)
            });
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var r = n(12),
            o = n(31),
            s = n(17),
            l = n(1),
            u = function(e) {
                function t(t) {
                    var n = e.call(this, t) || this;
                    return n.attributes = new o.default(n.domNode), n
                }
                return a(t, e), t.formats = function(e) {
                    return "string" == typeof this.tagName || (Array.isArray(this.tagName) ? e.tagName.toLowerCase() : void 0)
                }, t.prototype.format = function(e, t) {
                    var n = l.query(e);
                    n instanceof r.default ? this.attributes.attribute(n, t) : t && (null == n || e === this.statics.blotName && this.formats()[e] === t || this.replaceWith(e, t))
                }, t.prototype.formats = function() {
                    var e = this.attributes.values(),
                        t = this.statics.formats(this.domNode);
                    return null != t && (e[this.statics.blotName] = t), e
                }, t.prototype.replaceWith = function(t, n) {
                    var i = e.prototype.replaceWith.call(this, t, n);
                    return this.attributes.copy(i), i
                }, t.prototype.update = function(t, n) {
                    var i = this;
                    e.prototype.update.call(this, t, n), t.some((function(e) {
                        return e.target === i.domNode && "attributes" === e.type
                    })) && this.attributes.build()
                }, t.prototype.wrap = function(n, i) {
                    var a = e.prototype.wrap.call(this, n, i);
                    return a instanceof t && a.statics.scope === this.statics.scope && this.attributes.move(a), a
                }, t
            }(s.default);
        t.default = u
    }, function(e, t, n) {
        "use strict";
        var i, a = this && this.__extends || (i = Object.setPrototypeOf || {
                __proto__: []
            }
            instanceof Array && function(e, t) {
                e.__proto__ = t
            } || function(e, t) {
                for (var n in t) t.hasOwnProperty(n) && (e[n] = t[n])
            },
            function(e, t) {
                function n() {
                    this.constructor = e
                }
                i(e, t), e.prototype = null === t ? Object.create(t) : (n.prototype = t.prototype, new n)
            });
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var r = n(30),
            o = n(1),
            s = function(e) {
                function t() {
                    return null !== e && e.apply(this, arguments) || this
                }
                return a(t, e), t.value = function(e) {
                    return !0
                }, t.prototype.index = function(e, t) {
                    return this.domNode === e || this.domNode.compareDocumentPosition(e) & Node.DOCUMENT_POSITION_CONTAINED_BY ? Math.min(t, 1) : -1
                }, t.prototype.position = function(e, t) {
                    var n = [].indexOf.call(this.parent.domNode.childNodes, this.domNode);
                    return e > 0 && (n += 1), [this.parent.domNode, n]
                }, t.prototype.value = function() {
                    var e;
                    return (e = {})[this.statics.blotName] = this.statics.value(this.domNode) || !0, e
                }, t.scope = o.Scope.INLINE_BLOT, t
            }(r.default);
        t.default = s
    }, function(e, t, n) {
        var i = n(11),
            a = n(3),
            r = {
                attributes: {
                    compose: function(e, t, n) {
                        "object" != typeof e && (e = {}), "object" != typeof t && (t = {});
                        var i = a(!0, {}, t);
                        for (var r in n || (i = Object.keys(i).reduce((function(e, t) {
                                return null != i[t] && (e[t] = i[t]), e
                            }), {})), e) void 0 !== e[r] && void 0 === t[r] && (i[r] = e[r]);
                        return Object.keys(i).length > 0 ? i : void 0
                    },
                    diff: function(e, t) {
                        "object" != typeof e && (e = {}), "object" != typeof t && (t = {});
                        var n = Object.keys(e).concat(Object.keys(t)).reduce((function(n, a) {
                            return i(e[a], t[a]) || (n[a] = void 0 === t[a] ? null : t[a]), n
                        }), {});
                        return Object.keys(n).length > 0 ? n : void 0
                    },
                    transform: function(e, t, n) {
                        if ("object" != typeof e) return t;
                        if ("object" == typeof t) {
                            if (!n) return t;
                            var i = Object.keys(t).reduce((function(n, i) {
                                return void 0 === e[i] && (n[i] = t[i]), n
                            }), {});
                            return Object.keys(i).length > 0 ? i : void 0
                        }
                    }
                },
                iterator: function(e) {
                    return new o(e)
                },
                length: function(e) {
                    return "number" == typeof e.delete ? e.delete : "number" == typeof e.retain ? e.retain : "string" == typeof e.insert ? e.insert.length : 1
                }
            };

        function o(e) {
            this.ops = e, this.index = 0, this.offset = 0
        }
        o.prototype.hasNext = function() {
            return this.peekLength() < 1 / 0
        }, o.prototype.next = function(e) {
            e || (e = 1 / 0);
            var t = this.ops[this.index];
            if (t) {
                var n = this.offset,
                    i = r.length(t);
                if (e >= i - n ? (e = i - n, this.index += 1, this.offset = 0) : this.offset += e, "number" == typeof t.delete) return {
                    delete: e
                };
                var a = {};
                return t.attributes && (a.attributes = t.attributes), "number" == typeof t.retain ? a.retain = e : "string" == typeof t.insert ? a.insert = t.insert.substr(n, e) : a.insert = t.insert, a
            }
            return {
                retain: 1 / 0
            }
        }, o.prototype.peek = function() {
            return this.ops[this.index]
        }, o.prototype.peekLength = function() {
            return this.ops[this.index] ? r.length(this.ops[this.index]) - this.offset : 1 / 0
        }, o.prototype.peekType = function() {
            return this.ops[this.index] ? "number" == typeof this.ops[this.index].delete ? "delete" : "number" == typeof this.ops[this.index].retain ? "retain" : "insert" : "retain"
        }, o.prototype.rest = function() {
            if (this.hasNext()) {
                if (0 === this.offset) return this.ops.slice(this.index);
                var e = this.offset,
                    t = this.index,
                    n = this.next(),
                    i = this.ops.slice(this.index);
                return this.offset = e, this.index = t, [n].concat(i)
            }
            return []
        }, e.exports = r
    }, function(e, t) {
        var n = function() {
            "use strict";

            function e(e, t) {
                return null != t && e instanceof t
            }
            var t, n, i;
            try {
                t = Map
            } catch (e) {
                t = function() {}
            }
            try {
                n = Set
            } catch (e) {
                n = function() {}
            }
            try {
                i = Promise
            } catch (e) {
                i = function() {}
            }

            function a(r, s, l, u, c) {
                "object" == typeof s && (l = s.depth, u = s.prototype, c = s.includeNonEnumerable, s = s.circular);
                var d = [],
                    h = [],
                    f = "undefined" != typeof Buffer;
                return void 0 === s && (s = !0), void 0 === l && (l = 1 / 0),
                    function r(l, p) {
                        if (null === l) return null;
                        if (0 === p) return l;
                        var m, g;
                        if ("object" != typeof l) return l;
                        if (e(l, t)) m = new t;
                        else if (e(l, n)) m = new n;
                        else if (e(l, i)) m = new i((function(e, t) {
                            l.then((function(t) {
                                e(r(t, p - 1))
                            }), (function(e) {
                                t(r(e, p - 1))
                            }))
                        }));
                        else if (a.__isArray(l)) m = [];
                        else if (a.__isRegExp(l)) m = new RegExp(l.source, o(l)), l.lastIndex && (m.lastIndex = l.lastIndex);
                        else if (a.__isDate(l)) m = new Date(l.getTime());
                        else {
                            if (f && Buffer.isBuffer(l)) return m = Buffer.allocUnsafe ? Buffer.allocUnsafe(l.length) : new Buffer(l.length), l.copy(m), m;
                            e(l, Error) ? m = Object.create(l) : void 0 === u ? (g = Object.getPrototypeOf(l), m = Object.create(g)) : (m = Object.create(u), g = u)
                        }
                        if (s) {
                            var v = d.indexOf(l);
                            if (-1 != v) return h[v];
                            d.push(l), h.push(m)
                        }
                        for (var y in e(l, t) && l.forEach((function(e, t) {
                                var n = r(t, p - 1),
                                    i = r(e, p - 1);
                                m.set(n, i)
                            })), e(l, n) && l.forEach((function(e) {
                                var t = r(e, p - 1);
                                m.add(t)
                            })), l) {
                            var b;
                            g && (b = Object.getOwnPropertyDescriptor(g, y)), b && null == b.set || (m[y] = r(l[y], p - 1))
                        }
                        if (Object.getOwnPropertySymbols) {
                            var _ = Object.getOwnPropertySymbols(l);
                            for (y = 0; y < _.length; y++) {
                                var x = _[y];
                                (!(k = Object.getOwnPropertyDescriptor(l, x)) || k.enumerable || c) && (m[x] = r(l[x], p - 1), k.enumerable || Object.defineProperty(m, x, {
                                    enumerable: !1
                                }))
                            }
                        }
                        if (c) {
                            var w = Object.getOwnPropertyNames(l);
                            for (y = 0; y < w.length; y++) {
                                var k, M = w[y];
                                (k = Object.getOwnPropertyDescriptor(l, M)) && k.enumerable || (m[M] = r(l[M], p - 1), Object.defineProperty(m, M, {
                                    enumerable: !1
                                }))
                            }
                        }
                        return m
                    }(r, l)
            }

            function r(e) {
                return Object.prototype.toString.call(e)
            }

            function o(e) {
                var t = "";
                return e.global && (t += "g"), e.ignoreCase && (t += "i"), e.multiline && (t += "m"), t
            }
            return a.clonePrototype = function(e) {
                if (null === e) return null;
                var t = function() {};
                return t.prototype = e, new t
            }, a.__objToStr = r, a.__isDate = function(e) {
                return "object" == typeof e && "[object Date]" === r(e)
            }, a.__isArray = function(e) {
                return "object" == typeof e && "[object Array]" === r(e)
            }, a.__isRegExp = function(e) {
                return "object" == typeof e && "[object RegExp]" === r(e)
            }, a.__getRegExpFlags = o, a
        }();
        "object" == typeof e && e.exports && (e.exports = n)
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i = function(e, t) {
                if (Array.isArray(e)) return e;
                if (Symbol.iterator in Object(e)) return function(e, t) {
                    var n = [],
                        i = !0,
                        a = !1,
                        r = void 0;
                    try {
                        for (var o, s = e[Symbol.iterator](); !(i = (o = s.next()).done) && (n.push(o.value), !t || n.length !== t); i = !0);
                    } catch (e) {
                        a = !0, r = e
                    } finally {
                        try {
                            !i && s.return && s.return()
                        } finally {
                            if (a) throw r
                        }
                    }
                    return n
                }(e, t);
                throw new TypeError("Invalid attempt to destructure non-iterable instance")
            },
            a = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            r = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            o = f(n(0)),
            s = f(n(8)),
            l = n(4),
            u = f(l),
            c = f(n(16)),
            d = f(n(13)),
            h = f(n(25));

        function f(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }

        function p(e) {
            return e instanceof u.default || e instanceof l.BlockEmbed
        }
        var m = function(e) {
            function t(e, n) {
                ! function(e, t) {
                    if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
                }(this, t);
                var i = function(e, t) {
                    if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
                    return !t || "object" != typeof t && "function" != typeof t ? e : t
                }(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this, e));
                return i.emitter = n.emitter, Array.isArray(n.whitelist) && (i.whitelist = n.whitelist.reduce((function(e, t) {
                    return e[t] = !0, e
                }), {})), i.domNode.addEventListener("DOMNodeInserted", (function() {})), i.optimize(), i.enable(), i
            }
            return function(e, t) {
                if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                e.prototype = Object.create(t && t.prototype, {
                    constructor: {
                        value: e,
                        enumerable: !1,
                        writable: !0,
                        configurable: !0
                    }
                }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
            }(t, e), a(t, [{
                key: "batchStart",
                value: function() {
                    this.batch = !0
                }
            }, {
                key: "batchEnd",
                value: function() {
                    this.batch = !1, this.optimize()
                }
            }, {
                key: "deleteAt",
                value: function(e, n) {
                    var a = this.line(e),
                        o = i(a, 2),
                        s = o[0],
                        u = o[1],
                        h = this.line(e + n),
                        f = i(h, 1)[0];
                    if (r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "deleteAt", this).call(this, e, n), null != f && s !== f && u > 0) {
                        if (s instanceof l.BlockEmbed || f instanceof l.BlockEmbed) return void this.optimize();
                        if (s instanceof d.default) {
                            var p = s.newlineIndex(s.length(), !0);
                            if (p > -1 && (s = s.split(p + 1)) === f) return void this.optimize()
                        } else if (f instanceof d.default) {
                            var m = f.newlineIndex(0);
                            m > -1 && f.split(m + 1)
                        }
                        var g = f.children.head instanceof c.default ? null : f.children.head;
                        s.moveChildren(f, g), s.remove()
                    }
                    this.optimize()
                }
            }, {
                key: "enable",
                value: function() {
                    var e = !(arguments.length > 0 && void 0 !== arguments[0]) || arguments[0];
                    this.domNode.setAttribute("contenteditable", e)
                }
            }, {
                key: "formatAt",
                value: function(e, n, i, a) {
                    (null == this.whitelist || this.whitelist[i]) && (r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "formatAt", this).call(this, e, n, i, a), this.optimize())
                }
            }, {
                key: "insertAt",
                value: function(e, n, i) {
                    if (null == i || null == this.whitelist || this.whitelist[n]) {
                        if (e >= this.length())
                            if (null == i || null == o.default.query(n, o.default.Scope.BLOCK)) {
                                var a = o.default.create(this.statics.defaultChild);
                                this.appendChild(a), null == i && n.endsWith("\n") && (n = n.slice(0, -1)), a.insertAt(0, n, i)
                            } else {
                                var s = o.default.create(n, i);
                                this.appendChild(s)
                            }
                        else r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "insertAt", this).call(this, e, n, i);
                        this.optimize()
                    }
                }
            }, {
                key: "insertBefore",
                value: function(e, n) {
                    if (e.statics.scope === o.default.Scope.INLINE_BLOT) {
                        var i = o.default.create(this.statics.defaultChild);
                        i.appendChild(e), e = i
                    }
                    r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "insertBefore", this).call(this, e, n)
                }
            }, {
                key: "leaf",
                value: function(e) {
                    return this.path(e).pop() || [null, -1]
                }
            }, {
                key: "line",
                value: function(e) {
                    return e === this.length() ? this.line(e - 1) : this.descendant(p, e)
                }
            }, {
                key: "lines",
                value: function() {
                    var e = arguments.length > 0 && void 0 !== arguments[0] ? arguments[0] : 0,
                        t = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : Number.MAX_VALUE,
                        n = function e(t, n, i) {
                            var a = [],
                                r = i;
                            return t.children.forEachAt(n, i, (function(t, n, i) {
                                p(t) ? a.push(t) : t instanceof o.default.Container && (a = a.concat(e(t, n, r))), r -= i
                            })), a
                        };
                    return n(this, e, t)
                }
            }, {
                key: "optimize",
                value: function() {
                    var e = arguments.length > 0 && void 0 !== arguments[0] ? arguments[0] : [],
                        n = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : {};
                    !0 !== this.batch && (r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "optimize", this).call(this, e, n), e.length > 0 && this.emitter.emit(s.default.events.SCROLL_OPTIMIZE, e, n))
                }
            }, {
                key: "path",
                value: function(e) {
                    return r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "path", this).call(this, e).slice(1)
                }
            }, {
                key: "update",
                value: function(e) {
                    if (!0 !== this.batch) {
                        var n = s.default.sources.USER;
                        "string" == typeof e && (n = e), Array.isArray(e) || (e = this.observer.takeRecords()), e.length > 0 && this.emitter.emit(s.default.events.SCROLL_BEFORE_UPDATE, n, e), r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "update", this).call(this, e.concat([])), e.length > 0 && this.emitter.emit(s.default.events.SCROLL_UPDATE, n, e)
                    }
                }
            }]), t
        }(o.default.Scroll);
        m.blotName = "scroll", m.className = "ql-editor", m.tagName = "DIV", m.defaultChild = "block", m.allowedChildren = [u.default, l.BlockEmbed, h.default], t.default = m
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.SHORTKEY = t.default = void 0;
        var i = "function" == typeof Symbol && "symbol" == typeof Symbol.iterator ? function(e) {
                return typeof e
            } : function(e) {
                return e && "function" == typeof Symbol && e.constructor === Symbol && e !== Symbol.prototype ? "symbol" : typeof e
            },
            a = function(e, t) {
                if (Array.isArray(e)) return e;
                if (Symbol.iterator in Object(e)) return function(e, t) {
                    var n = [],
                        i = !0,
                        a = !1,
                        r = void 0;
                    try {
                        for (var o, s = e[Symbol.iterator](); !(i = (o = s.next()).done) && (n.push(o.value), !t || n.length !== t); i = !0);
                    } catch (e) {
                        a = !0, r = e
                    } finally {
                        try {
                            !i && s.return && s.return()
                        } finally {
                            if (a) throw r
                        }
                    }
                    return n
                }(e, t);
                throw new TypeError("Invalid attempt to destructure non-iterable instance")
            },
            r = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            o = m(n(21)),
            s = m(n(11)),
            l = m(n(3)),
            u = m(n(2)),
            c = m(n(20)),
            d = m(n(0)),
            h = m(n(5)),
            f = m(n(10)),
            p = m(n(9));

        function m(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }

        function g(e, t, n) {
            return t in e ? Object.defineProperty(e, t, {
                value: n,
                enumerable: !0,
                configurable: !0,
                writable: !0
            }) : e[t] = n, e
        }
        var v = (0, f.default)("quill:keyboard"),
            y = /Mac/i.test(navigator.platform) ? "metaKey" : "ctrlKey",
            b = function(e) {
                function t(e, n) {
                    ! function(e, t) {
                        if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
                    }(this, t);
                    var i = function(e, t) {
                        if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
                        return !t || "object" != typeof t && "function" != typeof t ? e : t
                    }(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this, e, n));
                    return i.bindings = {}, Object.keys(i.options.bindings).forEach((function(t) {
                        ("list autofill" !== t || null == e.scroll.whitelist || e.scroll.whitelist.list) && i.options.bindings[t] && i.addBinding(i.options.bindings[t])
                    })), i.addBinding({
                        key: t.keys.ENTER,
                        shiftKey: null
                    }, M), i.addBinding({
                        key: t.keys.ENTER,
                        metaKey: null,
                        ctrlKey: null,
                        altKey: null
                    }, (function() {})), /Firefox/i.test(navigator.userAgent) ? (i.addBinding({
                        key: t.keys.BACKSPACE
                    }, {
                        collapsed: !0
                    }, x), i.addBinding({
                        key: t.keys.DELETE
                    }, {
                        collapsed: !0
                    }, w)) : (i.addBinding({
                        key: t.keys.BACKSPACE
                    }, {
                        collapsed: !0,
                        prefix: /^.?$/
                    }, x), i.addBinding({
                        key: t.keys.DELETE
                    }, {
                        collapsed: !0,
                        suffix: /^.?$/
                    }, w)), i.addBinding({
                        key: t.keys.BACKSPACE
                    }, {
                        collapsed: !1
                    }, k), i.addBinding({
                        key: t.keys.DELETE
                    }, {
                        collapsed: !1
                    }, k), i.addBinding({
                        key: t.keys.BACKSPACE,
                        altKey: null,
                        ctrlKey: null,
                        metaKey: null,
                        shiftKey: null
                    }, {
                        collapsed: !0,
                        offset: 0
                    }, x), i.listen(), i
                }
                return function(e, t) {
                    if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                    e.prototype = Object.create(t && t.prototype, {
                        constructor: {
                            value: e,
                            enumerable: !1,
                            writable: !0,
                            configurable: !0
                        }
                    }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
                }(t, e), r(t, null, [{
                    key: "match",
                    value: function(e, t) {
                        return t = T(t), !["altKey", "ctrlKey", "metaKey", "shiftKey"].some((function(n) {
                            return !!t[n] !== e[n] && null !== t[n]
                        })) && t.key === (e.which || e.keyCode)
                    }
                }]), r(t, [{
                    key: "addBinding",
                    value: function(e) {
                        var t = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : {},
                            n = arguments.length > 2 && void 0 !== arguments[2] ? arguments[2] : {},
                            i = T(e);
                        if (null == i || null == i.key) return v.warn("Attempted to add invalid keyboard binding", i);
                        "function" == typeof t && (t = {
                            handler: t
                        }), "function" == typeof n && (n = {
                            handler: n
                        }), i = (0, l.default)(i, t, n), this.bindings[i.key] = this.bindings[i.key] || [], this.bindings[i.key].push(i)
                    }
                }, {
                    key: "listen",
                    value: function() {
                        var e = this;
                        this.quill.root.addEventListener("keydown", (function(n) {
                            if (!n.defaultPrevented) {
                                var r = n.which || n.keyCode,
                                    o = (e.bindings[r] || []).filter((function(e) {
                                        return t.match(n, e)
                                    }));
                                if (0 !== o.length) {
                                    var l = e.quill.getSelection();
                                    if (null != l && e.quill.hasFocus()) {
                                        var u = e.quill.getLine(l.index),
                                            c = a(u, 2),
                                            h = c[0],
                                            f = c[1],
                                            p = e.quill.getLeaf(l.index),
                                            m = a(p, 2),
                                            g = m[0],
                                            v = m[1],
                                            y = 0 === l.length ? [g, v] : e.quill.getLeaf(l.index + l.length),
                                            b = a(y, 2),
                                            _ = b[0],
                                            x = b[1],
                                            w = g instanceof d.default.Text ? g.value().slice(0, v) : "",
                                            k = _ instanceof d.default.Text ? _.value().slice(x) : "",
                                            M = {
                                                collapsed: 0 === l.length,
                                                empty: 0 === l.length && h.length() <= 1,
                                                format: e.quill.getFormat(l),
                                                offset: f,
                                                prefix: w,
                                                suffix: k
                                            };
                                        o.some((function(t) {
                                            if (null != t.collapsed && t.collapsed !== M.collapsed) return !1;
                                            if (null != t.empty && t.empty !== M.empty) return !1;
                                            if (null != t.offset && t.offset !== M.offset) return !1;
                                            if (Array.isArray(t.format)) {
                                                if (t.format.every((function(e) {
                                                        return null == M.format[e]
                                                    }))) return !1
                                            } else if ("object" === i(t.format) && !Object.keys(t.format).every((function(e) {
                                                    return !0 === t.format[e] ? null != M.format[e] : !1 === t.format[e] ? null == M.format[e] : (0, s.default)(t.format[e], M.format[e])
                                                }))) return !1;
                                            return !(null != t.prefix && !t.prefix.test(M.prefix)) && (!(null != t.suffix && !t.suffix.test(M.suffix)) && !0 !== t.handler.call(e, l, M))
                                        })) && n.preventDefault()
                                    }
                                }
                            }
                        }))
                    }
                }]), t
            }(p.default);

        function _(e, t) {
            var n, i = e === b.keys.LEFT ? "prefix" : "suffix";
            return g(n = {
                key: e,
                shiftKey: t,
                altKey: null
            }, i, /^$/), g(n, "handler", (function(n) {
                var i = n.index;
                e === b.keys.RIGHT && (i += n.length + 1);
                var r = this.quill.getLeaf(i);
                return !(a(r, 1)[0] instanceof d.default.Embed) || (e === b.keys.LEFT ? t ? this.quill.setSelection(n.index - 1, n.length + 1, h.default.sources.USER) : this.quill.setSelection(n.index - 1, h.default.sources.USER) : t ? this.quill.setSelection(n.index, n.length + 1, h.default.sources.USER) : this.quill.setSelection(n.index + n.length + 1, h.default.sources.USER), !1)
            })), n
        }

        function x(e, t) {
            if (!(0 === e.index || this.quill.getLength() <= 1)) {
                var n = this.quill.getLine(e.index),
                    i = a(n, 1)[0],
                    r = {};
                if (0 === t.offset) {
                    var o = this.quill.getLine(e.index - 1),
                        s = a(o, 1)[0];
                    if (null != s && s.length() > 1) {
                        var l = i.formats(),
                            u = this.quill.getFormat(e.index - 1, 1);
                        r = c.default.attributes.diff(l, u) || {}
                    }
                }
                var d = /[\uD800-\uDBFF][\uDC00-\uDFFF]$/.test(t.prefix) ? 2 : 1;
                this.quill.deleteText(e.index - d, d, h.default.sources.USER), Object.keys(r).length > 0 && this.quill.formatLine(e.index - d, d, r, h.default.sources.USER), this.quill.focus()
            }
        }

        function w(e, t) {
            var n = /^[\uD800-\uDBFF][\uDC00-\uDFFF]/.test(t.suffix) ? 2 : 1;
            if (!(e.index >= this.quill.getLength() - n)) {
                var i = {},
                    r = 0,
                    o = this.quill.getLine(e.index),
                    s = a(o, 1)[0];
                if (t.offset >= s.length() - 1) {
                    var l = this.quill.getLine(e.index + 1),
                        u = a(l, 1)[0];
                    if (u) {
                        var d = s.formats(),
                            f = this.quill.getFormat(e.index, 1);
                        i = c.default.attributes.diff(d, f) || {}, r = u.length()
                    }
                }
                this.quill.deleteText(e.index, n, h.default.sources.USER), Object.keys(i).length > 0 && this.quill.formatLine(e.index + r - 1, n, i, h.default.sources.USER)
            }
        }

        function k(e) {
            var t = this.quill.getLines(e),
                n = {};
            if (t.length > 1) {
                var i = t[0].formats(),
                    a = t[t.length - 1].formats();
                n = c.default.attributes.diff(a, i) || {}
            }
            this.quill.deleteText(e, h.default.sources.USER), Object.keys(n).length > 0 && this.quill.formatLine(e.index, 1, n, h.default.sources.USER), this.quill.setSelection(e.index, h.default.sources.SILENT), this.quill.focus()
        }

        function M(e, t) {
            var n = this;
            e.length > 0 && this.quill.scroll.deleteAt(e.index, e.length);
            var i = Object.keys(t.format).reduce((function(e, n) {
                return d.default.query(n, d.default.Scope.BLOCK) && !Array.isArray(t.format[n]) && (e[n] = t.format[n]), e
            }), {});
            this.quill.insertText(e.index, "\n", i, h.default.sources.USER), this.quill.setSelection(e.index + 1, h.default.sources.SILENT), this.quill.focus(), Object.keys(t.format).forEach((function(e) {
                null == i[e] && (Array.isArray(t.format[e]) || "link" !== e && n.quill.format(e, t.format[e], h.default.sources.USER))
            }))
        }

        function L(e) {
            return {
                key: b.keys.TAB,
                shiftKey: !e,
                format: {
                    "code-block": !0
                },
                handler: function(t) {
                    var n = d.default.query("code-block"),
                        i = t.index,
                        r = t.length,
                        o = this.quill.scroll.descendant(n, i),
                        s = a(o, 2),
                        l = s[0],
                        u = s[1];
                    if (null != l) {
                        var c = this.quill.getIndex(l),
                            f = l.newlineIndex(u, !0) + 1,
                            p = l.newlineIndex(c + u + r),
                            m = l.domNode.textContent.slice(f, p).split("\n");
                        u = 0, m.forEach((function(t, a) {
                            e ? (l.insertAt(f + u, n.TAB), u += n.TAB.length, 0 === a ? i += n.TAB.length : r += n.TAB.length) : t.startsWith(n.TAB) && (l.deleteAt(f + u, n.TAB.length), u -= n.TAB.length, 0 === a ? i -= n.TAB.length : r -= n.TAB.length), u += t.length + 1
                        })), this.quill.update(h.default.sources.USER), this.quill.setSelection(i, r, h.default.sources.SILENT)
                    }
                }
            }
        }

        function S(e) {
            return {
                key: e[0].toUpperCase(),
                shortKey: !0,
                handler: function(t, n) {
                    this.quill.format(e, !n.format[e], h.default.sources.USER)
                }
            }
        }

        function T(e) {
            if ("string" == typeof e || "number" == typeof e) return T({
                key: e
            });
            if ("object" === (void 0 === e ? "undefined" : i(e)) && (e = (0, o.default)(e, !1)), "string" == typeof e.key)
                if (null != b.keys[e.key.toUpperCase()]) e.key = b.keys[e.key.toUpperCase()];
                else {
                    if (1 !== e.key.length) return null;
                    e.key = e.key.toUpperCase().charCodeAt(0)
                } return e.shortKey && (e[y] = e.shortKey, delete e.shortKey), e
        }
        b.keys = {
            BACKSPACE: 8,
            TAB: 9,
            ENTER: 13,
            ESCAPE: 27,
            LEFT: 37,
            UP: 38,
            RIGHT: 39,
            DOWN: 40,
            DELETE: 46
        }, b.DEFAULTS = {
            bindings: {
                bold: S("bold"),
                italic: S("italic"),
                underline: S("underline"),
                indent: {
                    key: b.keys.TAB,
                    format: ["blockquote", "indent", "list"],
                    handler: function(e, t) {
                        if (t.collapsed && 0 !== t.offset) return !0;
                        this.quill.format("indent", "+1", h.default.sources.USER)
                    }
                },
                outdent: {
                    key: b.keys.TAB,
                    shiftKey: !0,
                    format: ["blockquote", "indent", "list"],
                    handler: function(e, t) {
                        if (t.collapsed && 0 !== t.offset) return !0;
                        this.quill.format("indent", "-1", h.default.sources.USER)
                    }
                },
                "outdent backspace": {
                    key: b.keys.BACKSPACE,
                    collapsed: !0,
                    shiftKey: null,
                    metaKey: null,
                    ctrlKey: null,
                    altKey: null,
                    format: ["indent", "list"],
                    offset: 0,
                    handler: function(e, t) {
                        null != t.format.indent ? this.quill.format("indent", "-1", h.default.sources.USER) : null != t.format.list && this.quill.format("list", !1, h.default.sources.USER)
                    }
                },
                "indent code-block": L(!0),
                "outdent code-block": L(!1),
                "remove tab": {
                    key: b.keys.TAB,
                    shiftKey: !0,
                    collapsed: !0,
                    prefix: /\t$/,
                    handler: function(e) {
                        this.quill.deleteText(e.index - 1, 1, h.default.sources.USER)
                    }
                },
                tab: {
                    key: b.keys.TAB,
                    handler: function(e) {
                        this.quill.history.cutoff();
                        var t = (new u.default).retain(e.index).delete(e.length).insert("\t");
                        this.quill.updateContents(t, h.default.sources.USER), this.quill.history.cutoff(), this.quill.setSelection(e.index + 1, h.default.sources.SILENT)
                    }
                },
                "list empty enter": {
                    key: b.keys.ENTER,
                    collapsed: !0,
                    format: ["list"],
                    empty: !0,
                    handler: function(e, t) {
                        this.quill.format("list", !1, h.default.sources.USER), t.format.indent && this.quill.format("indent", !1, h.default.sources.USER)
                    }
                },
                "checklist enter": {
                    key: b.keys.ENTER,
                    collapsed: !0,
                    format: {
                        list: "checked"
                    },
                    handler: function(e) {
                        var t = this.quill.getLine(e.index),
                            n = a(t, 2),
                            i = n[0],
                            r = n[1],
                            o = (0, l.default)({}, i.formats(), {
                                list: "checked"
                            }),
                            s = (new u.default).retain(e.index).insert("\n", o).retain(i.length() - r - 1).retain(1, {
                                list: "unchecked"
                            });
                        this.quill.updateContents(s, h.default.sources.USER), this.quill.setSelection(e.index + 1, h.default.sources.SILENT), this.quill.scrollIntoView()
                    }
                },
                "header enter": {
                    key: b.keys.ENTER,
                    collapsed: !0,
                    format: ["header"],
                    suffix: /^$/,
                    handler: function(e, t) {
                        var n = this.quill.getLine(e.index),
                            i = a(n, 2),
                            r = i[0],
                            o = i[1],
                            s = (new u.default).retain(e.index).insert("\n", t.format).retain(r.length() - o - 1).retain(1, {
                                header: null
                            });
                        this.quill.updateContents(s, h.default.sources.USER), this.quill.setSelection(e.index + 1, h.default.sources.SILENT), this.quill.scrollIntoView()
                    }
                },
                "list autofill": {
                    key: " ",
                    collapsed: !0,
                    format: {
                        list: !1
                    },
                    prefix: /^\s*?(\d+\.|-|\*|\[ ?\]|\[x\])$/,
                    handler: function(e, t) {
                        var n = t.prefix.length,
                            i = this.quill.getLine(e.index),
                            r = a(i, 2),
                            o = r[0],
                            s = r[1];
                        if (s > n) return !0;
                        var l = void 0;
                        switch (t.prefix.trim()) {
                            case "[]":
                            case "[ ]":
                                l = "unchecked";
                                break;
                            case "[x]":
                                l = "checked";
                                break;
                            case "-":
                            case "*":
                                l = "bullet";
                                break;
                            default:
                                l = "ordered"
                        }
                        this.quill.insertText(e.index, " ", h.default.sources.USER), this.quill.history.cutoff();
                        var c = (new u.default).retain(e.index - s).delete(n + 1).retain(o.length() - 2 - s).retain(1, {
                            list: l
                        });
                        this.quill.updateContents(c, h.default.sources.USER), this.quill.history.cutoff(), this.quill.setSelection(e.index - n, h.default.sources.SILENT)
                    }
                },
                "code exit": {
                    key: b.keys.ENTER,
                    collapsed: !0,
                    format: ["code-block"],
                    prefix: /\n\n$/,
                    suffix: /^\s+$/,
                    handler: function(e) {
                        var t = this.quill.getLine(e.index),
                            n = a(t, 2),
                            i = n[0],
                            r = n[1],
                            o = (new u.default).retain(e.index + i.length() - r - 2).retain(1, {
                                "code-block": null
                            }).delete(1);
                        this.quill.updateContents(o, h.default.sources.USER)
                    }
                },
                "embed left": _(b.keys.LEFT, !1),
                "embed left shift": _(b.keys.LEFT, !0),
                "embed right": _(b.keys.RIGHT, !1),
                "embed right shift": _(b.keys.RIGHT, !0)
            }
        }, t.default = b, t.SHORTKEY = y
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i = function(e, t) {
                if (Array.isArray(e)) return e;
                if (Symbol.iterator in Object(e)) return function(e, t) {
                    var n = [],
                        i = !0,
                        a = !1,
                        r = void 0;
                    try {
                        for (var o, s = e[Symbol.iterator](); !(i = (o = s.next()).done) && (n.push(o.value), !t || n.length !== t); i = !0);
                    } catch (e) {
                        a = !0, r = e
                    } finally {
                        try {
                            !i && s.return && s.return()
                        } finally {
                            if (a) throw r
                        }
                    }
                    return n
                }(e, t);
                throw new TypeError("Invalid attempt to destructure non-iterable instance")
            },
            a = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            r = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            o = l(n(0)),
            s = l(n(7));

        function l(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }
        var u = function(e) {
            function t(e, n) {
                ! function(e, t) {
                    if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
                }(this, t);
                var i = function(e, t) {
                    if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
                    return !t || "object" != typeof t && "function" != typeof t ? e : t
                }(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this, e));
                return i.selection = n, i.textNode = document.createTextNode(t.CONTENTS), i.domNode.appendChild(i.textNode), i._length = 0, i
            }
            return function(e, t) {
                if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                e.prototype = Object.create(t && t.prototype, {
                    constructor: {
                        value: e,
                        enumerable: !1,
                        writable: !0,
                        configurable: !0
                    }
                }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
            }(t, e), r(t, null, [{
                key: "value",
                value: function() {}
            }]), r(t, [{
                key: "detach",
                value: function() {
                    null != this.parent && this.parent.removeChild(this)
                }
            }, {
                key: "format",
                value: function(e, n) {
                    if (0 !== this._length) return a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "format", this).call(this, e, n);
                    for (var i = this, r = 0; null != i && i.statics.scope !== o.default.Scope.BLOCK_BLOT;) r += i.offset(i.parent), i = i.parent;
                    null != i && (this._length = t.CONTENTS.length, i.optimize(), i.formatAt(r, t.CONTENTS.length, e, n), this._length = 0)
                }
            }, {
                key: "index",
                value: function(e, n) {
                    return e === this.textNode ? 0 : a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "index", this).call(this, e, n)
                }
            }, {
                key: "length",
                value: function() {
                    return this._length
                }
            }, {
                key: "position",
                value: function() {
                    return [this.textNode, this.textNode.data.length]
                }
            }, {
                key: "remove",
                value: function() {
                    a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "remove", this).call(this), this.parent = null
                }
            }, {
                key: "restore",
                value: function() {
                    if (!this.selection.composing && null != this.parent) {
                        var e = this.textNode,
                            n = this.selection.getNativeRange(),
                            a = void 0,
                            r = void 0,
                            l = void 0;
                        if (null != n && n.start.node === e && n.end.node === e) {
                            var u = [e, n.start.offset, n.end.offset];
                            a = u[0], r = u[1], l = u[2]
                        }
                        for (; null != this.domNode.lastChild && this.domNode.lastChild !== this.textNode;) this.domNode.parentNode.insertBefore(this.domNode.lastChild, this.domNode);
                        if (this.textNode.data !== t.CONTENTS) {
                            var c = this.textNode.data.split(t.CONTENTS).join("");
                            this.next instanceof s.default ? (a = this.next.domNode, this.next.insertAt(0, c), this.textNode.data = t.CONTENTS) : (this.textNode.data = c, this.parent.insertBefore(o.default.create(this.textNode), this), this.textNode = document.createTextNode(t.CONTENTS), this.domNode.appendChild(this.textNode))
                        }
                        if (this.remove(), null != r) {
                            var d = [r, l].map((function(e) {
                                    return Math.max(0, Math.min(a.data.length, e - 1))
                                })),
                                h = i(d, 2);
                            return r = h[0], l = h[1], {
                                startNode: a,
                                startOffset: r,
                                endNode: a,
                                endOffset: l
                            }
                        }
                    }
                }
            }, {
                key: "update",
                value: function(e, t) {
                    var n = this;
                    if (e.some((function(e) {
                            return "characterData" === e.type && e.target === n.textNode
                        }))) {
                        var i = this.restore();
                        i && (t.range = i)
                    }
                }
            }, {
                key: "value",
                value: function() {
                    return ""
                }
            }]), t
        }(o.default.Embed);
        u.blotName = "cursor", u.className = "ql-cursor", u.tagName = "span", u.CONTENTS = "\ufeff", t.default = u
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i = o(n(0)),
            a = n(4),
            r = o(a);

        function o(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }

        function s(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function l(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }
        var u = function(e) {
            function t() {
                return s(this, t), l(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
            }
            return function(e, t) {
                if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                e.prototype = Object.create(t && t.prototype, {
                    constructor: {
                        value: e,
                        enumerable: !1,
                        writable: !0,
                        configurable: !0
                    }
                }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
            }(t, e), t
        }(i.default.Container);
        u.allowedChildren = [r.default, a.BlockEmbed, u], t.default = u
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.ColorStyle = t.ColorClass = t.ColorAttributor = void 0;
        var i, a = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            r = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            o = n(0),
            s = (i = o) && i.__esModule ? i : {
                default: i
            };

        function l(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function u(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }
        var c = function(e) {
                function t() {
                    return l(this, t), u(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
                }
                return function(e, t) {
                    if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                    e.prototype = Object.create(t && t.prototype, {
                        constructor: {
                            value: e,
                            enumerable: !1,
                            writable: !0,
                            configurable: !0
                        }
                    }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
                }(t, e), a(t, [{
                    key: "value",
                    value: function(e) {
                        var n = r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "value", this).call(this, e);
                        return n.startsWith("rgb(") ? (n = n.replace(/^[^\d]+/, "").replace(/[^\d]+$/, ""), "#" + n.split(",").map((function(e) {
                            return ("00" + parseInt(e).toString(16)).slice(-2)
                        })).join("")) : n
                    }
                }]), t
            }(s.default.Attributor.Style),
            d = new s.default.Attributor.Class("color", "ql-color", {
                scope: s.default.Scope.INLINE
            }),
            h = new c("color", "color", {
                scope: s.default.Scope.INLINE
            });
        t.ColorAttributor = c, t.ColorClass = d, t.ColorStyle = h
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.sanitize = t.default = void 0;
        var i, a = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            r = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            o = n(6);

        function s(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function l(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }
        var u = function(e) {
            function t() {
                return s(this, t), l(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
            }
            return function(e, t) {
                if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                e.prototype = Object.create(t && t.prototype, {
                    constructor: {
                        value: e,
                        enumerable: !1,
                        writable: !0,
                        configurable: !0
                    }
                }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
            }(t, e), a(t, [{
                key: "format",
                value: function(e, n) {
                    if (e !== this.statics.blotName || !n) return r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "format", this).call(this, e, n);
                    n = this.constructor.sanitize(n), this.domNode.setAttribute("href", n)
                }
            }], [{
                key: "create",
                value: function(e) {
                    var n = r(t.__proto__ || Object.getPrototypeOf(t), "create", this).call(this, e);
                    return e = this.sanitize(e), n.setAttribute("href", e), n.setAttribute("rel", "noopener noreferrer"), n.setAttribute("target", "_blank"), n
                }
            }, {
                key: "formats",
                value: function(e) {
                    return e.getAttribute("href")
                }
            }, {
                key: "sanitize",
                value: function(e) {
                    return c(e, this.PROTOCOL_WHITELIST) ? e : this.SANITIZED_URL
                }
            }]), t
        }(((i = o) && i.__esModule ? i : {
            default: i
        }).default);

        function c(e, t) {
            var n = document.createElement("a");
            n.href = e;
            var i = n.href.slice(0, n.href.indexOf(":"));
            return t.indexOf(i) > -1
        }
        u.blotName = "link", u.tagName = "A", u.SANITIZED_URL = "about:blank", u.PROTOCOL_WHITELIST = ["http", "https", "mailto", "tel"], t.default = u, t.sanitize = c
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i = "function" == typeof Symbol && "symbol" == typeof Symbol.iterator ? function(e) {
                return typeof e
            } : function(e) {
                return e && "function" == typeof Symbol && e.constructor === Symbol && e !== Symbol.prototype ? "symbol" : typeof e
            },
            a = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            r = s(n(23)),
            o = s(n(107));

        function s(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }
        var l = 0;

        function u(e, t) {
            e.setAttribute(t, !("true" === e.getAttribute(t)))
        }
        var c = function() {
            function e(t) {
                var n = this;
                ! function(e, t) {
                    if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
                }(this, e), this.select = t, this.container = document.createElement("span"), this.buildPicker(), this.select.style.display = "none", this.select.parentNode.insertBefore(this.container, this.select), this.label.addEventListener("mousedown", (function() {
                    n.togglePicker()
                })), this.label.addEventListener("keydown", (function(e) {
                    switch (e.keyCode) {
                        case r.default.keys.ENTER:
                            n.togglePicker();
                            break;
                        case r.default.keys.ESCAPE:
                            n.escape(), e.preventDefault()
                    }
                })), this.select.addEventListener("change", this.update.bind(this))
            }
            return a(e, [{
                key: "togglePicker",
                value: function() {
                    this.container.classList.toggle("ql-expanded"), u(this.label, "aria-expanded"), u(this.options, "aria-hidden")
                }
            }, {
                key: "buildItem",
                value: function(e) {
                    var t = this,
                        n = document.createElement("span");
                    return n.tabIndex = "0", n.setAttribute("role", "button"), n.classList.add("ql-picker-item"), e.hasAttribute("value") && n.setAttribute("data-value", e.getAttribute("value")), e.textContent && n.setAttribute("data-label", e.textContent), n.addEventListener("click", (function() {
                        t.selectItem(n, !0)
                    })), n.addEventListener("keydown", (function(e) {
                        switch (e.keyCode) {
                            case r.default.keys.ENTER:
                                t.selectItem(n, !0), e.preventDefault();
                                break;
                            case r.default.keys.ESCAPE:
                                t.escape(), e.preventDefault()
                        }
                    })), n
                }
            }, {
                key: "buildLabel",
                value: function() {
                    var e = document.createElement("span");
                    return e.classList.add("ql-picker-label"), e.innerHTML = o.default, e.tabIndex = "0", e.setAttribute("role", "button"), e.setAttribute("aria-expanded", "false"), this.container.appendChild(e), e
                }
            }, {
                key: "buildOptions",
                value: function() {
                    var e = this,
                        t = document.createElement("span");
                    t.classList.add("ql-picker-options"), t.setAttribute("aria-hidden", "true"), t.tabIndex = "-1", t.id = "ql-picker-options-" + l, l += 1, this.label.setAttribute("aria-controls", t.id), this.options = t, [].slice.call(this.select.options).forEach((function(n) {
                        var i = e.buildItem(n);
                        t.appendChild(i), !0 === n.selected && e.selectItem(i)
                    })), this.container.appendChild(t)
                }
            }, {
                key: "buildPicker",
                value: function() {
                    var e = this;
                    [].slice.call(this.select.attributes).forEach((function(t) {
                        e.container.setAttribute(t.name, t.value)
                    })), this.container.classList.add("ql-picker"), this.label = this.buildLabel(), this.buildOptions()
                }
            }, {
                key: "escape",
                value: function() {
                    var e = this;
                    this.close(), setTimeout((function() {
                        return e.label.focus()
                    }), 1)
                }
            }, {
                key: "close",
                value: function() {
                    this.container.classList.remove("ql-expanded"), this.label.setAttribute("aria-expanded", "false"), this.options.setAttribute("aria-hidden", "true")
                }
            }, {
                key: "selectItem",
                value: function(e) {
                    var t = arguments.length > 1 && void 0 !== arguments[1] && arguments[1],
                        n = this.container.querySelector(".ql-selected");
                    if (e !== n && (null != n && n.classList.remove("ql-selected"), null != e && (e.classList.add("ql-selected"), this.select.selectedIndex = [].indexOf.call(e.parentNode.children, e), e.hasAttribute("data-value") ? this.label.setAttribute("data-value", e.getAttribute("data-value")) : this.label.removeAttribute("data-value"), e.hasAttribute("data-label") ? this.label.setAttribute("data-label", e.getAttribute("data-label")) : this.label.removeAttribute("data-label"), t))) {
                        if ("function" == typeof Event) this.select.dispatchEvent(new Event("change"));
                        else if ("object" === ("undefined" == typeof Event ? "undefined" : i(Event))) {
                            var a = document.createEvent("Event");
                            a.initEvent("change", !0, !0), this.select.dispatchEvent(a)
                        }
                        this.close()
                    }
                }
            }, {
                key: "update",
                value: function() {
                    var e = void 0;
                    if (this.select.selectedIndex > -1) {
                        var t = this.container.querySelector(".ql-picker-options").children[this.select.selectedIndex];
                        e = this.select.options[this.select.selectedIndex], this.selectItem(t)
                    } else this.selectItem(null);
                    var n = null != e && e !== this.select.querySelector("option[selected]");
                    this.label.classList.toggle("ql-active", n)
                }
            }]), e
        }();
        t.default = c
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i = v(n(0)),
            a = v(n(5)),
            r = n(4),
            o = v(r),
            s = v(n(16)),
            l = v(n(25)),
            u = v(n(24)),
            c = v(n(35)),
            d = v(n(6)),
            h = v(n(22)),
            f = v(n(7)),
            p = v(n(55)),
            m = v(n(42)),
            g = v(n(23));

        function v(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }
        a.default.register({
            "blots/block": o.default,
            "blots/block/embed": r.BlockEmbed,
            "blots/break": s.default,
            "blots/container": l.default,
            "blots/cursor": u.default,
            "blots/embed": c.default,
            "blots/inline": d.default,
            "blots/scroll": h.default,
            "blots/text": f.default,
            "modules/clipboard": p.default,
            "modules/history": m.default,
            "modules/keyboard": g.default
        }), i.default.register(o.default, s.default, u.default, d.default, h.default, f.default), t.default = a.default
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i = n(1),
            a = function() {
                function e(e) {
                    this.domNode = e, this.domNode[i.DATA_KEY] = {
                        blot: this
                    }
                }
                return Object.defineProperty(e.prototype, "statics", {
                    get: function() {
                        return this.constructor
                    },
                    enumerable: !0,
                    configurable: !0
                }), e.create = function(e) {
                    if (null == this.tagName) throw new i.ParchmentError("Blot definition missing tagName");
                    var t;
                    return Array.isArray(this.tagName) ? ("string" == typeof e && (e = e.toUpperCase(), parseInt(e).toString() === e && (e = parseInt(e))), t = "number" == typeof e ? document.createElement(this.tagName[e - 1]) : this.tagName.indexOf(e) > -1 ? document.createElement(e) : document.createElement(this.tagName[0])) : t = document.createElement(this.tagName), this.className && t.classList.add(this.className), t
                }, e.prototype.attach = function() {
                    null != this.parent && (this.scroll = this.parent.scroll)
                }, e.prototype.clone = function() {
                    var e = this.domNode.cloneNode(!1);
                    return i.create(e)
                }, e.prototype.detach = function() {
                    null != this.parent && this.parent.removeChild(this), delete this.domNode[i.DATA_KEY]
                }, e.prototype.deleteAt = function(e, t) {
                    this.isolate(e, t).remove()
                }, e.prototype.formatAt = function(e, t, n, a) {
                    var r = this.isolate(e, t);
                    if (null != i.query(n, i.Scope.BLOT) && a) r.wrap(n, a);
                    else if (null != i.query(n, i.Scope.ATTRIBUTE)) {
                        var o = i.create(this.statics.scope);
                        r.wrap(o), o.format(n, a)
                    }
                }, e.prototype.insertAt = function(e, t, n) {
                    var a = null == n ? i.create("text", t) : i.create(t, n),
                        r = this.split(e);
                    this.parent.insertBefore(a, r)
                }, e.prototype.insertInto = function(e, t) {
                    void 0 === t && (t = null), null != this.parent && this.parent.children.remove(this);
                    var n = null;
                    e.children.insertBefore(this, t), null != t && (n = t.domNode), this.domNode.parentNode == e.domNode && this.domNode.nextSibling == n || e.domNode.insertBefore(this.domNode, n), this.parent = e, this.attach()
                }, e.prototype.isolate = function(e, t) {
                    var n = this.split(e);
                    return n.split(t), n
                }, e.prototype.length = function() {
                    return 1
                }, e.prototype.offset = function(e) {
                    return void 0 === e && (e = this.parent), null == this.parent || this == e ? 0 : this.parent.children.offset(this) + this.parent.offset(e)
                }, e.prototype.optimize = function(e) {
                    null != this.domNode[i.DATA_KEY] && delete this.domNode[i.DATA_KEY].mutations
                }, e.prototype.remove = function() {
                    null != this.domNode.parentNode && this.domNode.parentNode.removeChild(this.domNode), this.detach()
                }, e.prototype.replace = function(e) {
                    null != e.parent && (e.parent.insertBefore(this, e.next), e.remove())
                }, e.prototype.replaceWith = function(e, t) {
                    var n = "string" == typeof e ? i.create(e, t) : e;
                    return n.replace(this), n
                }, e.prototype.split = function(e, t) {
                    return 0 === e ? this : this.next
                }, e.prototype.update = function(e, t) {}, e.prototype.wrap = function(e, t) {
                    var n = "string" == typeof e ? i.create(e, t) : e;
                    return null != this.parent && this.parent.insertBefore(n, this.next), n.appendChild(this), n
                }, e.blotName = "abstract", e
            }();
        t.default = a
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i = n(12),
            a = n(32),
            r = n(33),
            o = n(1),
            s = function() {
                function e(e) {
                    this.attributes = {}, this.domNode = e, this.build()
                }
                return e.prototype.attribute = function(e, t) {
                    t ? e.add(this.domNode, t) && (null != e.value(this.domNode) ? this.attributes[e.attrName] = e : delete this.attributes[e.attrName]) : (e.remove(this.domNode), delete this.attributes[e.attrName])
                }, e.prototype.build = function() {
                    var e = this;
                    this.attributes = {};
                    var t = i.default.keys(this.domNode),
                        n = a.default.keys(this.domNode),
                        s = r.default.keys(this.domNode);
                    t.concat(n).concat(s).forEach((function(t) {
                        var n = o.query(t, o.Scope.ATTRIBUTE);
                        n instanceof i.default && (e.attributes[n.attrName] = n)
                    }))
                }, e.prototype.copy = function(e) {
                    var t = this;
                    Object.keys(this.attributes).forEach((function(n) {
                        var i = t.attributes[n].value(t.domNode);
                        e.format(n, i)
                    }))
                }, e.prototype.move = function(e) {
                    var t = this;
                    this.copy(e), Object.keys(this.attributes).forEach((function(e) {
                        t.attributes[e].remove(t.domNode)
                    })), this.attributes = {}
                }, e.prototype.values = function() {
                    var e = this;
                    return Object.keys(this.attributes).reduce((function(t, n) {
                        return t[n] = e.attributes[n].value(e.domNode), t
                    }), {})
                }, e
            }();
        t.default = s
    }, function(e, t, n) {
        "use strict";
        var i, a = this && this.__extends || (i = Object.setPrototypeOf || {
                __proto__: []
            }
            instanceof Array && function(e, t) {
                e.__proto__ = t
            } || function(e, t) {
                for (var n in t) t.hasOwnProperty(n) && (e[n] = t[n])
            },
            function(e, t) {
                function n() {
                    this.constructor = e
                }
                i(e, t), e.prototype = null === t ? Object.create(t) : (n.prototype = t.prototype, new n)
            });

        function r(e, t) {
            return (e.getAttribute("class") || "").split(/\s+/).filter((function(e) {
                return 0 === e.indexOf(t + "-")
            }))
        }
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var o = function(e) {
            function t() {
                return null !== e && e.apply(this, arguments) || this
            }
            return a(t, e), t.keys = function(e) {
                return (e.getAttribute("class") || "").split(/\s+/).map((function(e) {
                    return e.split("-").slice(0, -1).join("-")
                }))
            }, t.prototype.add = function(e, t) {
                return !!this.canAdd(e, t) && (this.remove(e), e.classList.add(this.keyName + "-" + t), !0)
            }, t.prototype.remove = function(e) {
                r(e, this.keyName).forEach((function(t) {
                    e.classList.remove(t)
                })), 0 === e.classList.length && e.removeAttribute("class")
            }, t.prototype.value = function(e) {
                var t = (r(e, this.keyName)[0] || "").slice(this.keyName.length + 1);
                return this.canAdd(e, t) ? t : ""
            }, t
        }(n(12).default);
        t.default = o
    }, function(e, t, n) {
        "use strict";
        var i, a = this && this.__extends || (i = Object.setPrototypeOf || {
                __proto__: []
            }
            instanceof Array && function(e, t) {
                e.__proto__ = t
            } || function(e, t) {
                for (var n in t) t.hasOwnProperty(n) && (e[n] = t[n])
            },
            function(e, t) {
                function n() {
                    this.constructor = e
                }
                i(e, t), e.prototype = null === t ? Object.create(t) : (n.prototype = t.prototype, new n)
            });

        function r(e) {
            var t = e.split("-"),
                n = t.slice(1).map((function(e) {
                    return e[0].toUpperCase() + e.slice(1)
                })).join("");
            return t[0] + n
        }
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var o = function(e) {
            function t() {
                return null !== e && e.apply(this, arguments) || this
            }
            return a(t, e), t.keys = function(e) {
                return (e.getAttribute("style") || "").split(";").map((function(e) {
                    return e.split(":")[0].trim()
                }))
            }, t.prototype.add = function(e, t) {
                return !!this.canAdd(e, t) && (e.style[r(this.keyName)] = t, !0)
            }, t.prototype.remove = function(e) {
                e.style[r(this.keyName)] = "", e.getAttribute("style") || e.removeAttribute("style")
            }, t.prototype.value = function(e) {
                var t = e.style[r(this.keyName)];
                return this.canAdd(e, t) ? t : ""
            }, t
        }(n(12).default);
        t.default = o
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i = function() {
            function e(e, t) {
                for (var n = 0; n < t.length; n++) {
                    var i = t[n];
                    i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                }
            }
            return function(t, n, i) {
                return n && e(t.prototype, n), i && e(t, i), t
            }
        }();
        var a = function() {
            function e(t, n) {
                ! function(e, t) {
                    if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
                }(this, e), this.quill = t, this.options = n, this.modules = {}
            }
            return i(e, [{
                key: "init",
                value: function() {
                    var e = this;
                    Object.keys(this.options.modules).forEach((function(t) {
                        null == e.modules[t] && e.addModule(t)
                    }))
                }
            }, {
                key: "addModule",
                value: function(e) {
                    var t = this.quill.constructor.import("modules/" + e);
                    return this.modules[e] = new t(this.quill, this.options.modules[e] || {}), this.modules[e]
                }
            }]), e
        }();
        a.DEFAULTS = {
            modules: {}
        }, a.themes = {
            default: a
        }, t.default = a
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            a = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            r = s(n(0)),
            o = s(n(7));

        function s(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }
        var l = "\ufeff",
            u = function(e) {
                function t(e) {
                    ! function(e, t) {
                        if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
                    }(this, t);
                    var n = function(e, t) {
                        if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
                        return !t || "object" != typeof t && "function" != typeof t ? e : t
                    }(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this, e));
                    return n.contentNode = document.createElement("span"), n.contentNode.setAttribute("contenteditable", !1), [].slice.call(n.domNode.childNodes).forEach((function(e) {
                        n.contentNode.appendChild(e)
                    })), n.leftGuard = document.createTextNode(l), n.rightGuard = document.createTextNode(l), n.domNode.appendChild(n.leftGuard), n.domNode.appendChild(n.contentNode), n.domNode.appendChild(n.rightGuard), n
                }
                return function(e, t) {
                    if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                    e.prototype = Object.create(t && t.prototype, {
                        constructor: {
                            value: e,
                            enumerable: !1,
                            writable: !0,
                            configurable: !0
                        }
                    }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
                }(t, e), i(t, [{
                    key: "index",
                    value: function(e, n) {
                        return e === this.leftGuard ? 0 : e === this.rightGuard ? 1 : a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "index", this).call(this, e, n)
                    }
                }, {
                    key: "restore",
                    value: function(e) {
                        var t = void 0,
                            n = void 0,
                            i = e.data.split(l).join("");
                        if (e === this.leftGuard)
                            if (this.prev instanceof o.default) {
                                var a = this.prev.length();
                                this.prev.insertAt(a, i), t = {
                                    startNode: this.prev.domNode,
                                    startOffset: a + i.length
                                }
                            } else n = document.createTextNode(i), this.parent.insertBefore(r.default.create(n), this), t = {
                                startNode: n,
                                startOffset: i.length
                            };
                        else e === this.rightGuard && (this.next instanceof o.default ? (this.next.insertAt(0, i), t = {
                            startNode: this.next.domNode,
                            startOffset: i.length
                        }) : (n = document.createTextNode(i), this.parent.insertBefore(r.default.create(n), this.next), t = {
                            startNode: n,
                            startOffset: i.length
                        }));
                        return e.data = l, t
                    }
                }, {
                    key: "update",
                    value: function(e, t) {
                        var n = this;
                        e.forEach((function(e) {
                            if ("characterData" === e.type && (e.target === n.leftGuard || e.target === n.rightGuard)) {
                                var i = n.restore(e.target);
                                i && (t.range = i)
                            }
                        }))
                    }
                }]), t
            }(r.default.Embed);
        t.default = u
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.AlignStyle = t.AlignClass = t.AlignAttribute = void 0;
        var i, a = n(0),
            r = (i = a) && i.__esModule ? i : {
                default: i
            };
        var o = {
                scope: r.default.Scope.BLOCK,
                whitelist: ["right", "center", "justify"]
            },
            s = new r.default.Attributor.Attribute("align", "align", o),
            l = new r.default.Attributor.Class("align", "ql-align", o),
            u = new r.default.Attributor.Style("align", "text-align", o);
        t.AlignAttribute = s, t.AlignClass = l, t.AlignStyle = u
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.BackgroundStyle = t.BackgroundClass = void 0;
        var i, a = n(0),
            r = (i = a) && i.__esModule ? i : {
                default: i
            },
            o = n(26);
        var s = new r.default.Attributor.Class("background", "ql-bg", {
                scope: r.default.Scope.INLINE
            }),
            l = new o.ColorAttributor("background", "background-color", {
                scope: r.default.Scope.INLINE
            });
        t.BackgroundClass = s, t.BackgroundStyle = l
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.DirectionStyle = t.DirectionClass = t.DirectionAttribute = void 0;
        var i, a = n(0),
            r = (i = a) && i.__esModule ? i : {
                default: i
            };
        var o = {
                scope: r.default.Scope.BLOCK,
                whitelist: ["rtl"]
            },
            s = new r.default.Attributor.Attribute("direction", "dir", o),
            l = new r.default.Attributor.Class("direction", "ql-direction", o),
            u = new r.default.Attributor.Style("direction", "direction", o);
        t.DirectionAttribute = s, t.DirectionClass = l, t.DirectionStyle = u
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.FontClass = t.FontStyle = void 0;
        var i, a = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            r = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            o = n(0),
            s = (i = o) && i.__esModule ? i : {
                default: i
            };

        function l(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function u(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }
        var c = {
                scope: s.default.Scope.INLINE,
                whitelist: ["serif", "monospace"]
            },
            d = new s.default.Attributor.Class("font", "ql-font", c),
            h = new(function(e) {
                function t() {
                    return l(this, t), u(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
                }
                return function(e, t) {
                    if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                    e.prototype = Object.create(t && t.prototype, {
                        constructor: {
                            value: e,
                            enumerable: !1,
                            writable: !0,
                            configurable: !0
                        }
                    }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
                }(t, e), a(t, [{
                    key: "value",
                    value: function(e) {
                        return r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "value", this).call(this, e).replace(/["']/g, "")
                    }
                }]), t
            }(s.default.Attributor.Style))("font", "font-family", c);
        t.FontStyle = h, t.FontClass = d
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.SizeStyle = t.SizeClass = void 0;
        var i, a = n(0),
            r = (i = a) && i.__esModule ? i : {
                default: i
            };
        var o = new r.default.Attributor.Class("size", "ql-size", {
                scope: r.default.Scope.INLINE,
                whitelist: ["small", "large", "huge"]
            }),
            s = new r.default.Attributor.Style("size", "font-size", {
                scope: r.default.Scope.INLINE,
                whitelist: ["10px", "18px", "32px"]
            });
        t.SizeClass = o, t.SizeStyle = s
    }, function(e, t, n) {
        "use strict";
        e.exports = {
            align: {
                "": n(76),
                center: n(77),
                right: n(78),
                justify: n(79)
            },
            background: n(80),
            blockquote: n(81),
            bold: n(82),
            clean: n(83),
            code: n(58),
            "code-block": n(58),
            color: n(84),
            direction: {
                "": n(85),
                rtl: n(86)
            },
            float: {
                center: n(87),
                full: n(88),
                left: n(89),
                right: n(90)
            },
            formula: n(91),
            header: {
                1: n(92),
                2: n(93)
            },
            italic: n(94),
            image: n(95),
            indent: {
                "+1": n(96),
                "-1": n(97)
            },
            link: n(98),
            list: {
                ordered: n(99),
                bullet: n(100),
                check: n(101)
            },
            script: {
                sub: n(102),
                super: n(103)
            },
            strike: n(104),
            underline: n(105),
            video: n(106)
        }
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.getLastChangeIndex = t.default = void 0;
        var i = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            a = o(n(0)),
            r = o(n(5));

        function o(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }
        var s = function(e) {
            function t(e, n) {
                ! function(e, t) {
                    if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
                }(this, t);
                var i = function(e, t) {
                    if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
                    return !t || "object" != typeof t && "function" != typeof t ? e : t
                }(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this, e, n));
                return i.lastRecorded = 0, i.ignoreChange = !1, i.clear(), i.quill.on(r.default.events.EDITOR_CHANGE, (function(e, t, n, a) {
                    e !== r.default.events.TEXT_CHANGE || i.ignoreChange || (i.options.userOnly && a !== r.default.sources.USER ? i.transform(t) : i.record(t, n))
                })), i.quill.keyboard.addBinding({
                    key: "Z",
                    shortKey: !0
                }, i.undo.bind(i)), i.quill.keyboard.addBinding({
                    key: "Z",
                    shortKey: !0,
                    shiftKey: !0
                }, i.redo.bind(i)), /Win/i.test(navigator.platform) && i.quill.keyboard.addBinding({
                    key: "Y",
                    shortKey: !0
                }, i.redo.bind(i)), i
            }
            return function(e, t) {
                if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                e.prototype = Object.create(t && t.prototype, {
                    constructor: {
                        value: e,
                        enumerable: !1,
                        writable: !0,
                        configurable: !0
                    }
                }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
            }(t, e), i(t, [{
                key: "change",
                value: function(e, t) {
                    if (0 !== this.stack[e].length) {
                        var n = this.stack[e].pop();
                        this.stack[t].push(n), this.lastRecorded = 0, this.ignoreChange = !0, this.quill.updateContents(n[e], r.default.sources.USER), this.ignoreChange = !1;
                        var i = l(n[e]);
                        this.quill.setSelection(i)
                    }
                }
            }, {
                key: "clear",
                value: function() {
                    this.stack = {
                        undo: [],
                        redo: []
                    }
                }
            }, {
                key: "cutoff",
                value: function() {
                    this.lastRecorded = 0
                }
            }, {
                key: "record",
                value: function(e, t) {
                    if (0 !== e.ops.length) {
                        this.stack.redo = [];
                        var n = this.quill.getContents().diff(t),
                            i = Date.now();
                        if (this.lastRecorded + this.options.delay > i && this.stack.undo.length > 0) {
                            var a = this.stack.undo.pop();
                            n = n.compose(a.undo), e = a.redo.compose(e)
                        } else this.lastRecorded = i;
                        this.stack.undo.push({
                            redo: e,
                            undo: n
                        }), this.stack.undo.length > this.options.maxStack && this.stack.undo.shift()
                    }
                }
            }, {
                key: "redo",
                value: function() {
                    this.change("redo", "undo")
                }
            }, {
                key: "transform",
                value: function(e) {
                    this.stack.undo.forEach((function(t) {
                        t.undo = e.transform(t.undo, !0), t.redo = e.transform(t.redo, !0)
                    })), this.stack.redo.forEach((function(t) {
                        t.undo = e.transform(t.undo, !0), t.redo = e.transform(t.redo, !0)
                    }))
                }
            }, {
                key: "undo",
                value: function() {
                    this.change("undo", "redo")
                }
            }]), t
        }(o(n(9)).default);

        function l(e) {
            var t = e.reduce((function(e, t) {
                    return e += t.delete || 0
                }), 0),
                n = e.length() - t;
            return function(e) {
                var t = e.ops[e.ops.length - 1];
                return null != t && (null != t.insert ? "string" == typeof t.insert && t.insert.endsWith("\n") : null != t.attributes && Object.keys(t.attributes).some((function(e) {
                    return null != a.default.query(e, a.default.Scope.BLOCK)
                })))
            }(e) && (n -= 1), n
        }
        s.DEFAULTS = {
            delay: 1e3,
            maxStack: 100,
            userOnly: !1
        }, t.default = s, t.getLastChangeIndex = l
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.default = t.BaseTooltip = void 0;
        var i = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            a = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            r = p(n(3)),
            o = p(n(2)),
            s = p(n(8)),
            l = p(n(23)),
            u = p(n(34)),
            c = p(n(59)),
            d = p(n(60)),
            h = p(n(28)),
            f = p(n(61));

        function p(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }

        function m(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function g(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }

        function v(e, t) {
            if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
            e.prototype = Object.create(t && t.prototype, {
                constructor: {
                    value: e,
                    enumerable: !1,
                    writable: !0,
                    configurable: !0
                }
            }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
        }
        var y = [!1, "center", "right", "justify"],
            b = ["#000000", "#e60000", "#ff9900", "#ffff00", "#008a00", "#0066cc", "#9933ff", "#ffffff", "#facccc", "#ffebcc", "#ffffcc", "#cce8cc", "#cce0f5", "#ebd6ff", "#bbbbbb", "#f06666", "#ffc266", "#ffff66", "#66b966", "#66a3e0", "#c285ff", "#888888", "#a10000", "#b26b00", "#b2b200", "#006100", "#0047b2", "#6b24b2", "#444444", "#5c0000", "#663d00", "#666600", "#003700", "#002966", "#3d1466"],
            _ = [!1, "serif", "monospace"],
            x = ["1", "2", "3", !1],
            w = ["small", !1, "large", "huge"],
            k = function(e) {
                function t(e, n) {
                    m(this, t);
                    var i = g(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this, e, n));
                    return e.emitter.listenDOM("click", document.body, (function t(n) {
                        if (!document.body.contains(e.root)) return document.body.removeEventListener("click", t);
                        null == i.tooltip || i.tooltip.root.contains(n.target) || document.activeElement === i.tooltip.textbox || i.quill.hasFocus() || i.tooltip.hide(), null != i.pickers && i.pickers.forEach((function(e) {
                            e.container.contains(n.target) || e.close()
                        }))
                    })), i
                }
                return v(t, e), i(t, [{
                    key: "addModule",
                    value: function(e) {
                        var n = a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "addModule", this).call(this, e);
                        return "toolbar" === e && this.extendToolbar(n), n
                    }
                }, {
                    key: "buildButtons",
                    value: function(e, t) {
                        e.forEach((function(e) {
                            (e.getAttribute("class") || "").split(/\s+/).forEach((function(n) {
                                if (n.startsWith("ql-") && (n = n.slice("ql-".length), null != t[n]))
                                    if ("direction" === n) e.innerHTML = t[n][""] + t[n].rtl;
                                    else if ("string" == typeof t[n]) e.innerHTML = t[n];
                                else {
                                    var i = e.value || "";
                                    null != i && t[n][i] && (e.innerHTML = t[n][i])
                                }
                            }))
                        }))
                    }
                }, {
                    key: "buildPickers",
                    value: function(e, t) {
                        var n = this;
                        this.pickers = e.map((function(e) {
                            if (e.classList.contains("ql-align")) return null == e.querySelector("option") && L(e, y), new d.default(e, t.align);
                            if (e.classList.contains("ql-background") || e.classList.contains("ql-color")) {
                                var n = e.classList.contains("ql-background") ? "background" : "color";
                                return null == e.querySelector("option") && L(e, b, "background" === n ? "#ffffff" : "#000000"), new c.default(e, t[n])
                            }
                            return null == e.querySelector("option") && (e.classList.contains("ql-font") ? L(e, _) : e.classList.contains("ql-header") ? L(e, x) : e.classList.contains("ql-size") && L(e, w)), new h.default(e)
                        }));
                        this.quill.on(s.default.events.EDITOR_CHANGE, (function() {
                            n.pickers.forEach((function(e) {
                                e.update()
                            }))
                        }))
                    }
                }]), t
            }(u.default);
        k.DEFAULTS = (0, r.default)(!0, {}, u.default.DEFAULTS, {
            modules: {
                toolbar: {
                    handlers: {
                        formula: function() {
                            this.quill.theme.tooltip.edit("formula")
                        },
                        image: function() {
                            var e = this,
                                t = this.container.querySelector("input.ql-image[type=file]");
                            null == t && ((t = document.createElement("input")).setAttribute("type", "file"), t.setAttribute("accept", "image/png, image/gif, image/jpeg, image/bmp, image/x-icon"), t.classList.add("ql-image"), t.addEventListener("change", (function() {
                                if (null != t.files && null != t.files[0]) {
                                    var n = new FileReader;
                                    n.onload = function(n) {
                                        var i = e.quill.getSelection(!0);
                                        e.quill.updateContents((new o.default).retain(i.index).delete(i.length).insert({
                                            image: n.target.result
                                        }), s.default.sources.USER), e.quill.setSelection(i.index + 1, s.default.sources.SILENT), t.value = ""
                                    }, n.readAsDataURL(t.files[0])
                                }
                            })), this.container.appendChild(t)), t.click()
                        },
                        video: function() {
                            this.quill.theme.tooltip.edit("video")
                        }
                    }
                }
            }
        });
        var M = function(e) {
            function t(e, n) {
                m(this, t);
                var i = g(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this, e, n));
                return i.textbox = i.root.querySelector('input[type="text"]'), i.listen(), i
            }
            return v(t, e), i(t, [{
                key: "listen",
                value: function() {
                    var e = this;
                    this.textbox.addEventListener("keydown", (function(t) {
                        l.default.match(t, "enter") ? (e.save(), t.preventDefault()) : l.default.match(t, "escape") && (e.cancel(), t.preventDefault())
                    }))
                }
            }, {
                key: "cancel",
                value: function() {
                    this.hide()
                }
            }, {
                key: "edit",
                value: function() {
                    var e = arguments.length > 0 && void 0 !== arguments[0] ? arguments[0] : "link",
                        t = arguments.length > 1 && void 0 !== arguments[1] ? arguments[1] : null;
                    this.root.classList.remove("ql-hidden"), this.root.classList.add("ql-editing"), null != t ? this.textbox.value = t : e !== this.root.getAttribute("data-mode") && (this.textbox.value = ""), this.position(this.quill.getBounds(this.quill.selection.savedRange)), this.textbox.select(), this.textbox.setAttribute("placeholder", this.textbox.getAttribute("data-" + e) || ""), this.root.setAttribute("data-mode", e)
                }
            }, {
                key: "restoreFocus",
                value: function() {
                    var e = this.quill.scrollingContainer.scrollTop;
                    this.quill.focus(), this.quill.scrollingContainer.scrollTop = e
                }
            }, {
                key: "save",
                value: function() {
                    var e = this.textbox.value;
                    switch (this.root.getAttribute("data-mode")) {
                        case "link":
                            var t = this.quill.root.scrollTop;
                            this.linkRange ? (this.quill.formatText(this.linkRange, "link", e, s.default.sources.USER), delete this.linkRange) : (this.restoreFocus(), this.quill.format("link", e, s.default.sources.USER)), this.quill.root.scrollTop = t;
                            break;
                        case "video":
                            e = function(e) {
                                var t = e.match(/^(?:(https?):\/\/)?(?:(?:www|m)\.)?youtube\.com\/watch.*v=([a-zA-Z0-9_-]+)/) || e.match(/^(?:(https?):\/\/)?(?:(?:www|m)\.)?youtu\.be\/([a-zA-Z0-9_-]+)/);
                                if (t) return (t[1] || "https") + "://www.youtube.com/embed/" + t[2] + "?showinfo=0";
                                if (t = e.match(/^(?:(https?):\/\/)?(?:www\.)?vimeo\.com\/(\d+)/)) return (t[1] || "https") + "://player.vimeo.com/video/" + t[2] + "/";
                                return e
                            }(e);
                        case "formula":
                            if (!e) break;
                            var n = this.quill.getSelection(!0);
                            if (null != n) {
                                var i = n.index + n.length;
                                this.quill.insertEmbed(i, this.root.getAttribute("data-mode"), e, s.default.sources.USER), "formula" === this.root.getAttribute("data-mode") && this.quill.insertText(i + 1, " ", s.default.sources.USER), this.quill.setSelection(i + 2, s.default.sources.USER)
                            }
                    }
                    this.textbox.value = "", this.hide()
                }
            }]), t
        }(f.default);

        function L(e, t) {
            var n = arguments.length > 2 && void 0 !== arguments[2] && arguments[2];
            t.forEach((function(t) {
                var i = document.createElement("option");
                t === n ? i.setAttribute("selected", "selected") : i.setAttribute("value", t), e.appendChild(i)
            }))
        }
        t.BaseTooltip = M, t.default = k
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i = function() {
            function e() {
                this.head = this.tail = null, this.length = 0
            }
            return e.prototype.append = function() {
                for (var e = [], t = 0; t < arguments.length; t++) e[t] = arguments[t];
                this.insertBefore(e[0], null), e.length > 1 && this.append.apply(this, e.slice(1))
            }, e.prototype.contains = function(e) {
                for (var t, n = this.iterator(); t = n();)
                    if (t === e) return !0;
                return !1
            }, e.prototype.insertBefore = function(e, t) {
                e && (e.next = t, null != t ? (e.prev = t.prev, null != t.prev && (t.prev.next = e), t.prev = e, t === this.head && (this.head = e)) : null != this.tail ? (this.tail.next = e, e.prev = this.tail, this.tail = e) : (e.prev = null, this.head = this.tail = e), this.length += 1)
            }, e.prototype.offset = function(e) {
                for (var t = 0, n = this.head; null != n;) {
                    if (n === e) return t;
                    t += n.length(), n = n.next
                }
                return -1
            }, e.prototype.remove = function(e) {
                this.contains(e) && (null != e.prev && (e.prev.next = e.next), null != e.next && (e.next.prev = e.prev), e === this.head && (this.head = e.next), e === this.tail && (this.tail = e.prev), this.length -= 1)
            }, e.prototype.iterator = function(e) {
                return void 0 === e && (e = this.head),
                    function() {
                        var t = e;
                        return null != e && (e = e.next), t
                    }
            }, e.prototype.find = function(e, t) {
                void 0 === t && (t = !1);
                for (var n, i = this.iterator(); n = i();) {
                    var a = n.length();
                    if (e < a || t && e === a && (null == n.next || 0 !== n.next.length())) return [n, e];
                    e -= a
                }
                return [null, 0]
            }, e.prototype.forEach = function(e) {
                for (var t, n = this.iterator(); t = n();) e(t)
            }, e.prototype.forEachAt = function(e, t, n) {
                if (!(t <= 0))
                    for (var i, a = this.find(e), r = a[0], o = e - a[1], s = this.iterator(r);
                        (i = s()) && o < e + t;) {
                        var l = i.length();
                        e > o ? n(i, e - o, Math.min(t, o + l - e)) : n(i, 0, Math.min(l, e + t - o)), o += l
                    }
            }, e.prototype.map = function(e) {
                return this.reduce((function(t, n) {
                    return t.push(e(n)), t
                }), [])
            }, e.prototype.reduce = function(e, t) {
                for (var n, i = this.iterator(); n = i();) t = e(t, n);
                return t
            }, e
        }();
        t.default = i
    }, function(e, t, n) {
        "use strict";
        var i, a = this && this.__extends || (i = Object.setPrototypeOf || {
                __proto__: []
            }
            instanceof Array && function(e, t) {
                e.__proto__ = t
            } || function(e, t) {
                for (var n in t) t.hasOwnProperty(n) && (e[n] = t[n])
            },
            function(e, t) {
                function n() {
                    this.constructor = e
                }
                i(e, t), e.prototype = null === t ? Object.create(t) : (n.prototype = t.prototype, new n)
            });
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var r = n(17),
            o = n(1),
            s = {
                attributes: !0,
                characterData: !0,
                characterDataOldValue: !0,
                childList: !0,
                subtree: !0
            },
            l = function(e) {
                function t(t) {
                    var n = e.call(this, t) || this;
                    return n.scroll = n, n.observer = new MutationObserver((function(e) {
                        n.update(e)
                    })), n.observer.observe(n.domNode, s), n.attach(), n
                }
                return a(t, e), t.prototype.detach = function() {
                    e.prototype.detach.call(this), this.observer.disconnect()
                }, t.prototype.deleteAt = function(t, n) {
                    this.update(), 0 === t && n === this.length() ? this.children.forEach((function(e) {
                        e.remove()
                    })) : e.prototype.deleteAt.call(this, t, n)
                }, t.prototype.formatAt = function(t, n, i, a) {
                    this.update(), e.prototype.formatAt.call(this, t, n, i, a)
                }, t.prototype.insertAt = function(t, n, i) {
                    this.update(), e.prototype.insertAt.call(this, t, n, i)
                }, t.prototype.optimize = function(t, n) {
                    var i = this;
                    void 0 === t && (t = []), void 0 === n && (n = {}), e.prototype.optimize.call(this, n);
                    for (var a = [].slice.call(this.observer.takeRecords()); a.length > 0;) t.push(a.pop());
                    for (var s = function(e, t) {
                            void 0 === t && (t = !0), null != e && e !== i && null != e.domNode.parentNode && (null == e.domNode[o.DATA_KEY].mutations && (e.domNode[o.DATA_KEY].mutations = []), t && s(e.parent))
                        }, l = function(e) {
                            null != e.domNode[o.DATA_KEY] && null != e.domNode[o.DATA_KEY].mutations && (e instanceof r.default && e.children.forEach(l), e.optimize(n))
                        }, u = t, c = 0; u.length > 0; c += 1) {
                        if (c >= 100) throw new Error("[Parchment] Maximum optimize iterations reached");
                        for (u.forEach((function(e) {
                                var t = o.find(e.target, !0);
                                null != t && (t.domNode === e.target && ("childList" === e.type ? (s(o.find(e.previousSibling, !1)), [].forEach.call(e.addedNodes, (function(e) {
                                    var t = o.find(e, !1);
                                    s(t, !1), t instanceof r.default && t.children.forEach((function(e) {
                                        s(e, !1)
                                    }))
                                }))) : "attributes" === e.type && s(t.prev)), s(t))
                            })), this.children.forEach(l), a = (u = [].slice.call(this.observer.takeRecords())).slice(); a.length > 0;) t.push(a.pop())
                    }
                }, t.prototype.update = function(t, n) {
                    var i = this;
                    void 0 === n && (n = {}), (t = t || this.observer.takeRecords()).map((function(e) {
                        var t = o.find(e.target, !0);
                        return null == t ? null : null == t.domNode[o.DATA_KEY].mutations ? (t.domNode[o.DATA_KEY].mutations = [e], t) : (t.domNode[o.DATA_KEY].mutations.push(e), null)
                    })).forEach((function(e) {
                        null != e && e !== i && null != e.domNode[o.DATA_KEY] && e.update(e.domNode[o.DATA_KEY].mutations || [], n)
                    })), null != this.domNode[o.DATA_KEY].mutations && e.prototype.update.call(this, this.domNode[o.DATA_KEY].mutations, n), this.optimize(t, n)
                }, t.blotName = "scroll", t.defaultChild = "block", t.scope = o.Scope.BLOCK_BLOT, t.tagName = "DIV", t
            }(r.default);
        t.default = l
    }, function(e, t, n) {
        "use strict";
        var i, a = this && this.__extends || (i = Object.setPrototypeOf || {
                __proto__: []
            }
            instanceof Array && function(e, t) {
                e.__proto__ = t
            } || function(e, t) {
                for (var n in t) t.hasOwnProperty(n) && (e[n] = t[n])
            },
            function(e, t) {
                function n() {
                    this.constructor = e
                }
                i(e, t), e.prototype = null === t ? Object.create(t) : (n.prototype = t.prototype, new n)
            });
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var r = n(18),
            o = n(1);
        var s = function(e) {
            function t() {
                return null !== e && e.apply(this, arguments) || this
            }
            return a(t, e), t.formats = function(n) {
                if (n.tagName !== t.tagName) return e.formats.call(this, n)
            }, t.prototype.format = function(n, i) {
                var a = this;
                n !== this.statics.blotName || i ? e.prototype.format.call(this, n, i) : (this.children.forEach((function(e) {
                    e instanceof r.default || (e = e.wrap(t.blotName, !0)), a.attributes.copy(e)
                })), this.unwrap())
            }, t.prototype.formatAt = function(t, n, i, a) {
                null != this.formats()[i] || o.query(i, o.Scope.ATTRIBUTE) ? this.isolate(t, n).format(i, a) : e.prototype.formatAt.call(this, t, n, i, a)
            }, t.prototype.optimize = function(n) {
                e.prototype.optimize.call(this, n);
                var i = this.formats();
                if (0 === Object.keys(i).length) return this.unwrap();
                var a = this.next;
                a instanceof t && a.prev === this && function(e, t) {
                    if (Object.keys(e).length !== Object.keys(t).length) return !1;
                    for (var n in e)
                        if (e[n] !== t[n]) return !1;
                    return !0
                }(i, a.formats()) && (a.moveChildren(this), a.remove())
            }, t.blotName = "inline", t.scope = o.Scope.INLINE_BLOT, t.tagName = "SPAN", t
        }(r.default);
        t.default = s
    }, function(e, t, n) {
        "use strict";
        var i, a = this && this.__extends || (i = Object.setPrototypeOf || {
                __proto__: []
            }
            instanceof Array && function(e, t) {
                e.__proto__ = t
            } || function(e, t) {
                for (var n in t) t.hasOwnProperty(n) && (e[n] = t[n])
            },
            function(e, t) {
                function n() {
                    this.constructor = e
                }
                i(e, t), e.prototype = null === t ? Object.create(t) : (n.prototype = t.prototype, new n)
            });
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var r = n(18),
            o = n(1),
            s = function(e) {
                function t() {
                    return null !== e && e.apply(this, arguments) || this
                }
                return a(t, e), t.formats = function(n) {
                    var i = o.query(t.blotName).tagName;
                    if (n.tagName !== i) return e.formats.call(this, n)
                }, t.prototype.format = function(n, i) {
                    null != o.query(n, o.Scope.BLOCK) && (n !== this.statics.blotName || i ? e.prototype.format.call(this, n, i) : this.replaceWith(t.blotName))
                }, t.prototype.formatAt = function(t, n, i, a) {
                    null != o.query(i, o.Scope.BLOCK) ? this.format(i, a) : e.prototype.formatAt.call(this, t, n, i, a)
                }, t.prototype.insertAt = function(t, n, i) {
                    if (null == i || null != o.query(n, o.Scope.INLINE)) e.prototype.insertAt.call(this, t, n, i);
                    else {
                        var a = this.split(t),
                            r = o.create(n, i);
                        a.parent.insertBefore(r, a)
                    }
                }, t.prototype.update = function(t, n) {
                    navigator.userAgent.match(/Trident/) ? this.build() : e.prototype.update.call(this, t, n)
                }, t.blotName = "block", t.scope = o.Scope.BLOCK_BLOT, t.tagName = "P", t
            }(r.default);
        t.default = s
    }, function(e, t, n) {
        "use strict";
        var i, a = this && this.__extends || (i = Object.setPrototypeOf || {
                __proto__: []
            }
            instanceof Array && function(e, t) {
                e.__proto__ = t
            } || function(e, t) {
                for (var n in t) t.hasOwnProperty(n) && (e[n] = t[n])
            },
            function(e, t) {
                function n() {
                    this.constructor = e
                }
                i(e, t), e.prototype = null === t ? Object.create(t) : (n.prototype = t.prototype, new n)
            });
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var r = function(e) {
            function t() {
                return null !== e && e.apply(this, arguments) || this
            }
            return a(t, e), t.formats = function(e) {}, t.prototype.format = function(t, n) {
                e.prototype.formatAt.call(this, 0, this.length(), t, n)
            }, t.prototype.formatAt = function(t, n, i, a) {
                0 === t && n === this.length() ? this.format(i, a) : e.prototype.formatAt.call(this, t, n, i, a)
            }, t.prototype.formats = function() {
                return this.statics.formats(this.domNode)
            }, t
        }(n(19).default);
        t.default = r
    }, function(e, t, n) {
        "use strict";
        var i, a = this && this.__extends || (i = Object.setPrototypeOf || {
                __proto__: []
            }
            instanceof Array && function(e, t) {
                e.__proto__ = t
            } || function(e, t) {
                for (var n in t) t.hasOwnProperty(n) && (e[n] = t[n])
            },
            function(e, t) {
                function n() {
                    this.constructor = e
                }
                i(e, t), e.prototype = null === t ? Object.create(t) : (n.prototype = t.prototype, new n)
            });
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var r = n(19),
            o = n(1),
            s = function(e) {
                function t(t) {
                    var n = e.call(this, t) || this;
                    return n.text = n.statics.value(n.domNode), n
                }
                return a(t, e), t.create = function(e) {
                    return document.createTextNode(e)
                }, t.value = function(e) {
                    var t = e.data;
                    return t.normalize && (t = t.normalize()), t
                }, t.prototype.deleteAt = function(e, t) {
                    this.domNode.data = this.text = this.text.slice(0, e) + this.text.slice(e + t)
                }, t.prototype.index = function(e, t) {
                    return this.domNode === e ? t : -1
                }, t.prototype.insertAt = function(t, n, i) {
                    null == i ? (this.text = this.text.slice(0, t) + n + this.text.slice(t), this.domNode.data = this.text) : e.prototype.insertAt.call(this, t, n, i)
                }, t.prototype.length = function() {
                    return this.text.length
                }, t.prototype.optimize = function(n) {
                    e.prototype.optimize.call(this, n), this.text = this.statics.value(this.domNode), 0 === this.text.length ? this.remove() : this.next instanceof t && this.next.prev === this && (this.insertAt(this.length(), this.next.value()), this.next.remove())
                }, t.prototype.position = function(e, t) {
                    return void 0 === t && (t = !1), [this.domNode, e]
                }, t.prototype.split = function(e, t) {
                    if (void 0 === t && (t = !1), !t) {
                        if (0 === e) return this;
                        if (e === this.length()) return this.next
                    }
                    var n = o.create(this.domNode.splitText(e));
                    return this.parent.insertBefore(n, this.next), this.text = this.statics.value(this.domNode), n
                }, t.prototype.update = function(e, t) {
                    var n = this;
                    e.some((function(e) {
                        return "characterData" === e.type && e.target === n.domNode
                    })) && (this.text = this.statics.value(this.domNode))
                }, t.prototype.value = function() {
                    return this.text
                }, t.blotName = "text", t.scope = o.Scope.INLINE_BLOT, t
            }(r.default);
        t.default = s
    }, function(e, t, n) {
        "use strict";
        var i = document.createElement("div");
        if (i.classList.toggle("test-class", !1), i.classList.contains("test-class")) {
            var a = DOMTokenList.prototype.toggle;
            DOMTokenList.prototype.toggle = function(e, t) {
                return arguments.length > 1 && !this.contains(e) == !t ? t : a.call(this, e)
            }
        }
        String.prototype.startsWith || (String.prototype.startsWith = function(e, t) {
            return t = t || 0, this.substr(t, e.length) === e
        }), String.prototype.endsWith || (String.prototype.endsWith = function(e, t) {
            var n = this.toString();
            ("number" != typeof t || !isFinite(t) || Math.floor(t) !== t || t > n.length) && (t = n.length), t -= e.length;
            var i = n.indexOf(e, t);
            return -1 !== i && i === t
        }), Array.prototype.find || Object.defineProperty(Array.prototype, "find", {
            value: function(e) {
                if (null === this) throw new TypeError("Array.prototype.find called on null or undefined");
                if ("function" != typeof e) throw new TypeError("predicate must be a function");
                for (var t, n = Object(this), i = n.length >>> 0, a = arguments[1], r = 0; r < i; r++)
                    if (t = n[r], e.call(a, t, r, n)) return t
            }
        }), document.addEventListener("DOMContentLoaded", (function() {
            document.execCommand("enableObjectResizing", !1, !1), document.execCommand("autoUrlDetect", !1, !1)
        }))
    }, function(e, t) {
        var n = -1;

        function i(e, t, l) {
            if (e == t) return e ? [
                [0, e]
            ] : [];
            (l < 0 || e.length < l) && (l = null);
            var c = r(e, t),
                d = e.substring(0, c);
            c = o(e = e.substring(c), t = t.substring(c));
            var h = e.substring(e.length - c),
                f = function(e, t) {
                    var s;
                    if (!e) return [
                        [1, t]
                    ];
                    if (!t) return [
                        [n, e]
                    ];
                    var l = e.length > t.length ? e : t,
                        u = e.length > t.length ? t : e,
                        c = l.indexOf(u);
                    if (-1 != c) return s = [
                        [1, l.substring(0, c)],
                        [0, u],
                        [1, l.substring(c + u.length)]
                    ], e.length > t.length && (s[0][0] = s[2][0] = n), s;
                    if (1 == u.length) return [
                        [n, e],
                        [1, t]
                    ];
                    var d = function(e, t) {
                        var n = e.length > t.length ? e : t,
                            i = e.length > t.length ? t : e;
                        if (n.length < 4 || 2 * i.length < n.length) return null;

                        function a(e, t, n) {
                            for (var i, a, s, l, u = e.substring(n, n + Math.floor(e.length / 4)), c = -1, d = ""; - 1 != (c = t.indexOf(u, c + 1));) {
                                var h = r(e.substring(n), t.substring(c)),
                                    f = o(e.substring(0, n), t.substring(0, c));
                                d.length < f + h && (d = t.substring(c - f, c) + t.substring(c, c + h), i = e.substring(0, n - f), a = e.substring(n + h), s = t.substring(0, c - f), l = t.substring(c + h))
                            }
                            return 2 * d.length >= e.length ? [i, a, s, l, d] : null
                        }
                        var s, l, u, c, d, h = a(n, i, Math.ceil(n.length / 4)),
                            f = a(n, i, Math.ceil(n.length / 2));
                        if (!h && !f) return null;
                        s = f ? h && h[4].length > f[4].length ? h : f : h;
                        e.length > t.length ? (l = s[0], u = s[1], c = s[2], d = s[3]) : (c = s[0], d = s[1], l = s[2], u = s[3]);
                        var p = s[4];
                        return [l, u, c, d, p]
                    }(e, t);
                    if (d) {
                        var h = d[0],
                            f = d[1],
                            p = d[2],
                            m = d[3],
                            g = d[4],
                            v = i(h, p),
                            y = i(f, m);
                        return v.concat([
                            [0, g]
                        ], y)
                    }
                    return function(e, t) {
                        for (var i = e.length, r = t.length, o = Math.ceil((i + r) / 2), s = o, l = 2 * o, u = new Array(l), c = new Array(l), d = 0; d < l; d++) u[d] = -1, c[d] = -1;
                        u[s + 1] = 0, c[s + 1] = 0;
                        for (var h = i - r, f = h % 2 != 0, p = 0, m = 0, g = 0, v = 0, y = 0; y < o; y++) {
                            for (var b = -y + p; b <= y - m; b += 2) {
                                for (var _ = s + b, x = (S = b == -y || b != y && u[_ - 1] < u[_ + 1] ? u[_ + 1] : u[_ - 1] + 1) - b; S < i && x < r && e.charAt(S) == t.charAt(x);) S++, x++;
                                if (u[_] = S, S > i) m += 2;
                                else if (x > r) p += 2;
                                else if (f) {
                                    if ((M = s + h - b) >= 0 && M < l && -1 != c[M])
                                        if (S >= (k = i - c[M])) return a(e, t, S, x)
                                }
                            }
                            for (var w = -y + g; w <= y - v; w += 2) {
                                for (var k, M = s + w, L = (k = w == -y || w != y && c[M - 1] < c[M + 1] ? c[M + 1] : c[M - 1] + 1) - w; k < i && L < r && e.charAt(i - k - 1) == t.charAt(r - L - 1);) k++, L++;
                                if (c[M] = k, k > i) v += 2;
                                else if (L > r) g += 2;
                                else if (!f) {
                                    if ((_ = s + h - w) >= 0 && _ < l && -1 != u[_]) {
                                        var S;
                                        x = s + (S = u[_]) - _;
                                        if (S >= (k = i - k)) return a(e, t, S, x)
                                    }
                                }
                            }
                        }
                        return [
                            [n, e],
                            [1, t]
                        ]
                    }(e, t)
                }(e = e.substring(0, e.length - c), t = t.substring(0, t.length - c));
            return d && f.unshift([0, d]), h && f.push([0, h]), s(f), null != l && (f = function(e, t) {
                var i = function(e, t) {
                        if (0 === t) return [0, e];
                        for (var i = 0, a = 0; a < e.length; a++) {
                            var r = e[a];
                            if (r[0] === n || 0 === r[0]) {
                                var o = i + r[1].length;
                                if (t === o) return [a + 1, e];
                                if (t < o) {
                                    e = e.slice();
                                    var s = t - i,
                                        l = [r[0], r[1].slice(0, s)],
                                        u = [r[0], r[1].slice(s)];
                                    return e.splice(a, 1, l, u), [a + 1, e]
                                }
                                i = o
                            }
                        }
                        throw new Error("cursor_pos is out of bounds!")
                    }(e, t),
                    a = i[1],
                    r = i[0],
                    o = a[r],
                    s = a[r + 1];
                if (null == o) return e;
                if (0 !== o[0]) return e;
                if (null != s && o[1] + s[1] === s[1] + o[1]) return a.splice(r, 2, s, o), u(a, r, 2);
                if (null != s && 0 === s[1].indexOf(o[1])) {
                    a.splice(r, 2, [s[0], o[1]], [0, o[1]]);
                    var l = s[1].slice(o[1].length);
                    return l.length > 0 && a.splice(r + 2, 0, [s[0], l]), u(a, r, 3)
                }
                return e
            }(f, l)), f = function(e) {
                for (var t = !1, i = function(e) {
                        return e.charCodeAt(0) >= 56320 && e.charCodeAt(0) <= 57343
                    }, a = function(e) {
                        return e.charCodeAt(e.length - 1) >= 55296 && e.charCodeAt(e.length - 1) <= 56319
                    }, r = 2; r < e.length; r += 1) 0 === e[r - 2][0] && a(e[r - 2][1]) && e[r - 1][0] === n && i(e[r - 1][1]) && 1 === e[r][0] && i(e[r][1]) && (t = !0, e[r - 1][1] = e[r - 2][1].slice(-1) + e[r - 1][1], e[r][1] = e[r - 2][1].slice(-1) + e[r][1], e[r - 2][1] = e[r - 2][1].slice(0, -1));
                if (!t) return e;
                var o = [];
                for (r = 0; r < e.length; r += 1) e[r][1].length > 0 && o.push(e[r]);
                return o
            }(f)
        }

        function a(e, t, n, a) {
            var r = e.substring(0, n),
                o = t.substring(0, a),
                s = e.substring(n),
                l = t.substring(a),
                u = i(r, o),
                c = i(s, l);
            return u.concat(c)
        }

        function r(e, t) {
            if (!e || !t || e.charAt(0) != t.charAt(0)) return 0;
            for (var n = 0, i = Math.min(e.length, t.length), a = i, r = 0; n < a;) e.substring(r, a) == t.substring(r, a) ? r = n = a : i = a, a = Math.floor((i - n) / 2 + n);
            return a
        }

        function o(e, t) {
            if (!e || !t || e.charAt(e.length - 1) != t.charAt(t.length - 1)) return 0;
            for (var n = 0, i = Math.min(e.length, t.length), a = i, r = 0; n < a;) e.substring(e.length - a, e.length - r) == t.substring(t.length - a, t.length - r) ? r = n = a : i = a, a = Math.floor((i - n) / 2 + n);
            return a
        }

        function s(e) {
            e.push([0, ""]);
            for (var t, i = 0, a = 0, l = 0, u = "", c = ""; i < e.length;) switch (e[i][0]) {
                case 1:
                    l++, c += e[i][1], i++;
                    break;
                case n:
                    a++, u += e[i][1], i++;
                    break;
                case 0:
                    a + l > 1 ? (0 !== a && 0 !== l && (0 !== (t = r(c, u)) && (i - a - l > 0 && 0 == e[i - a - l - 1][0] ? e[i - a - l - 1][1] += c.substring(0, t) : (e.splice(0, 0, [0, c.substring(0, t)]), i++), c = c.substring(t), u = u.substring(t)), 0 !== (t = o(c, u)) && (e[i][1] = c.substring(c.length - t) + e[i][1], c = c.substring(0, c.length - t), u = u.substring(0, u.length - t))), 0 === a ? e.splice(i - l, a + l, [1, c]) : 0 === l ? e.splice(i - a, a + l, [n, u]) : e.splice(i - a - l, a + l, [n, u], [1, c]), i = i - a - l + (a ? 1 : 0) + (l ? 1 : 0) + 1) : 0 !== i && 0 == e[i - 1][0] ? (e[i - 1][1] += e[i][1], e.splice(i, 1)) : i++, l = 0, a = 0, u = "", c = ""
            }
            "" === e[e.length - 1][1] && e.pop();
            var d = !1;
            for (i = 1; i < e.length - 1;) 0 == e[i - 1][0] && 0 == e[i + 1][0] && (e[i][1].substring(e[i][1].length - e[i - 1][1].length) == e[i - 1][1] ? (e[i][1] = e[i - 1][1] + e[i][1].substring(0, e[i][1].length - e[i - 1][1].length), e[i + 1][1] = e[i - 1][1] + e[i + 1][1], e.splice(i - 1, 1), d = !0) : e[i][1].substring(0, e[i + 1][1].length) == e[i + 1][1] && (e[i - 1][1] += e[i + 1][1], e[i][1] = e[i][1].substring(e[i + 1][1].length) + e[i + 1][1], e.splice(i + 1, 1), d = !0)), i++;
            d && s(e)
        }
        var l = i;

        function u(e, t, n) {
            for (var i = t + n - 1; i >= 0 && i >= t - 1; i--)
                if (i + 1 < e.length) {
                    var a = e[i],
                        r = e[i + 1];
                    a[0] === r[1] && e.splice(i, 2, [a[0], a[1] + r[1]])
                } return e
        }
        l.INSERT = 1, l.DELETE = n, l.EQUAL = 0, e.exports = l
    }, function(e, t) {
        function n(e) {
            var t = [];
            for (var n in e) t.push(n);
            return t
        }(e.exports = "function" == typeof Object.keys ? Object.keys : n).shim = n
    }, function(e, t) {
        var n = "[object Arguments]" == function() {
            return Object.prototype.toString.call(arguments)
        }();

        function i(e) {
            return "[object Arguments]" == Object.prototype.toString.call(e)
        }

        function a(e) {
            return e && "object" == typeof e && "number" == typeof e.length && Object.prototype.hasOwnProperty.call(e, "callee") && !Object.prototype.propertyIsEnumerable.call(e, "callee") || !1
        }(t = e.exports = n ? i : a).supported = i, t.unsupported = a
    }, function(e, t) {
        "use strict";
        var n = Object.prototype.hasOwnProperty,
            i = "~";

        function a() {}

        function r(e, t, n) {
            this.fn = e, this.context = t, this.once = n || !1
        }

        function o() {
            this._events = new a, this._eventsCount = 0
        }
        Object.create && (a.prototype = Object.create(null), (new a).__proto__ || (i = !1)), o.prototype.eventNames = function() {
            var e, t, a = [];
            if (0 === this._eventsCount) return a;
            for (t in e = this._events) n.call(e, t) && a.push(i ? t.slice(1) : t);
            return Object.getOwnPropertySymbols ? a.concat(Object.getOwnPropertySymbols(e)) : a
        }, o.prototype.listeners = function(e, t) {
            var n = i ? i + e : e,
                a = this._events[n];
            if (t) return !!a;
            if (!a) return [];
            if (a.fn) return [a.fn];
            for (var r = 0, o = a.length, s = new Array(o); r < o; r++) s[r] = a[r].fn;
            return s
        }, o.prototype.emit = function(e, t, n, a, r, o) {
            var s = i ? i + e : e;
            if (!this._events[s]) return !1;
            var l, u, c = this._events[s],
                d = arguments.length;
            if (c.fn) {
                switch (c.once && this.removeListener(e, c.fn, void 0, !0), d) {
                    case 1:
                        return c.fn.call(c.context), !0;
                    case 2:
                        return c.fn.call(c.context, t), !0;
                    case 3:
                        return c.fn.call(c.context, t, n), !0;
                    case 4:
                        return c.fn.call(c.context, t, n, a), !0;
                    case 5:
                        return c.fn.call(c.context, t, n, a, r), !0;
                    case 6:
                        return c.fn.call(c.context, t, n, a, r, o), !0
                }
                for (u = 1, l = new Array(d - 1); u < d; u++) l[u - 1] = arguments[u];
                c.fn.apply(c.context, l)
            } else {
                var h, f = c.length;
                for (u = 0; u < f; u++) switch (c[u].once && this.removeListener(e, c[u].fn, void 0, !0), d) {
                    case 1:
                        c[u].fn.call(c[u].context);
                        break;
                    case 2:
                        c[u].fn.call(c[u].context, t);
                        break;
                    case 3:
                        c[u].fn.call(c[u].context, t, n);
                        break;
                    case 4:
                        c[u].fn.call(c[u].context, t, n, a);
                        break;
                    default:
                        if (!l)
                            for (h = 1, l = new Array(d - 1); h < d; h++) l[h - 1] = arguments[h];
                        c[u].fn.apply(c[u].context, l)
                }
            }
            return !0
        }, o.prototype.on = function(e, t, n) {
            var a = new r(t, n || this),
                o = i ? i + e : e;
            return this._events[o] ? this._events[o].fn ? this._events[o] = [this._events[o], a] : this._events[o].push(a) : (this._events[o] = a, this._eventsCount++), this
        }, o.prototype.once = function(e, t, n) {
            var a = new r(t, n || this, !0),
                o = i ? i + e : e;
            return this._events[o] ? this._events[o].fn ? this._events[o] = [this._events[o], a] : this._events[o].push(a) : (this._events[o] = a, this._eventsCount++), this
        }, o.prototype.removeListener = function(e, t, n, r) {
            var o = i ? i + e : e;
            if (!this._events[o]) return this;
            if (!t) return 0 == --this._eventsCount ? this._events = new a : delete this._events[o], this;
            var s = this._events[o];
            if (s.fn) s.fn !== t || r && !s.once || n && s.context !== n || (0 == --this._eventsCount ? this._events = new a : delete this._events[o]);
            else {
                for (var l = 0, u = [], c = s.length; l < c; l++)(s[l].fn !== t || r && !s[l].once || n && s[l].context !== n) && u.push(s[l]);
                u.length ? this._events[o] = 1 === u.length ? u[0] : u : 0 == --this._eventsCount ? this._events = new a : delete this._events[o]
            }
            return this
        }, o.prototype.removeAllListeners = function(e) {
            var t;
            return e ? (t = i ? i + e : e, this._events[t] && (0 == --this._eventsCount ? this._events = new a : delete this._events[t])) : (this._events = new a, this._eventsCount = 0), this
        }, o.prototype.off = o.prototype.removeListener, o.prototype.addListener = o.prototype.on, o.prototype.setMaxListeners = function() {
            return this
        }, o.prefixed = i, o.EventEmitter = o, void 0 !== e && (e.exports = o)
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.matchText = t.matchSpacing = t.matchNewline = t.matchBlot = t.matchAttributor = t.default = void 0;
        var i = "function" == typeof Symbol && "symbol" == typeof Symbol.iterator ? function(e) {
                return typeof e
            } : function(e) {
                return e && "function" == typeof Symbol && e.constructor === Symbol && e !== Symbol.prototype ? "symbol" : typeof e
            },
            a = function(e, t) {
                if (Array.isArray(e)) return e;
                if (Symbol.iterator in Object(e)) return function(e, t) {
                    var n = [],
                        i = !0,
                        a = !1,
                        r = void 0;
                    try {
                        for (var o, s = e[Symbol.iterator](); !(i = (o = s.next()).done) && (n.push(o.value), !t || n.length !== t); i = !0);
                    } catch (e) {
                        a = !0, r = e
                    } finally {
                        try {
                            !i && s.return && s.return()
                        } finally {
                            if (a) throw r
                        }
                    }
                    return n
                }(e, t);
                throw new TypeError("Invalid attempt to destructure non-iterable instance")
            },
            r = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            o = b(n(3)),
            s = b(n(2)),
            l = b(n(0)),
            u = b(n(5)),
            c = b(n(10)),
            d = b(n(9)),
            h = n(36),
            f = n(37),
            p = b(n(13)),
            m = n(26),
            g = n(38),
            v = n(39),
            y = n(40);

        function b(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }

        function _(e, t, n) {
            return t in e ? Object.defineProperty(e, t, {
                value: n,
                enumerable: !0,
                configurable: !0,
                writable: !0
            }) : e[t] = n, e
        }
        var x = (0, c.default)("quill:clipboard"),
            w = "__ql-matcher",
            k = [
                [Node.TEXT_NODE, N],
                [Node.TEXT_NODE, I],
                ["br", function(e, t) {
                    D(t, "\n") || t.insert("\n");
                    return t
                }],
                [Node.ELEMENT_NODE, I],
                [Node.ELEMENT_NODE, P],
                [Node.ELEMENT_NODE, j],
                [Node.ELEMENT_NODE, Y],
                [Node.ELEMENT_NODE, function(e, t) {
                    var n = {},
                        i = e.style || {};
                    i.fontStyle && "italic" === A(e).fontStyle && (n.italic = !0);
                    i.fontWeight && (A(e).fontWeight.startsWith("bold") || parseInt(A(e).fontWeight) >= 700) && (n.bold = !0);
                    Object.keys(n).length > 0 && (t = T(t, n));
                    parseFloat(i.textIndent || 0) > 0 && (t = (new s.default).insert("\t").concat(t));
                    return t
                }],
                ["li", function(e, t) {
                    var n = l.default.query(e);
                    if (null == n || "list-item" !== n.blotName || !D(t, "\n")) return t;
                    var i = -1,
                        a = e.parentNode;
                    for (; !a.classList.contains("ql-clipboard");) "list" === (l.default.query(a) || {}).blotName && (i += 1), a = a.parentNode;
                    return i <= 0 ? t : t.compose((new s.default).retain(t.length() - 1).retain(1, {
                        indent: i
                    }))
                }],
                ["b", O.bind(O, "bold")],
                ["i", O.bind(O, "italic")],
                ["style", function() {
                    return new s.default
                }]
            ],
            M = [h.AlignAttribute, g.DirectionAttribute].reduce((function(e, t) {
                return e[t.keyName] = t, e
            }), {}),
            L = [h.AlignStyle, f.BackgroundStyle, m.ColorStyle, g.DirectionStyle, v.FontStyle, y.SizeStyle].reduce((function(e, t) {
                return e[t.keyName] = t, e
            }), {}),
            S = function(e) {
                function t(e, n) {
                    ! function(e, t) {
                        if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
                    }(this, t);
                    var i = function(e, t) {
                        if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
                        return !t || "object" != typeof t && "function" != typeof t ? e : t
                    }(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this, e, n));
                    return i.quill.root.addEventListener("paste", i.onPaste.bind(i)), i.container = i.quill.addContainer("ql-clipboard"), i.container.setAttribute("contenteditable", !0), i.container.setAttribute("tabindex", -1), i.matchers = [], k.concat(i.options.matchers).forEach((function(e) {
                        var t = a(e, 2),
                            r = t[0],
                            o = t[1];
                        (n.matchVisual || o !== j) && i.addMatcher(r, o)
                    })), i
                }
                return function(e, t) {
                    if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                    e.prototype = Object.create(t && t.prototype, {
                        constructor: {
                            value: e,
                            enumerable: !1,
                            writable: !0,
                            configurable: !0
                        }
                    }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
                }(t, e), r(t, [{
                    key: "addMatcher",
                    value: function(e, t) {
                        this.matchers.push([e, t])
                    }
                }, {
                    key: "convert",
                    value: function(e) {
                        if ("string" == typeof e) return this.container.innerHTML = e.replace(/\>\r?\n +\</g, "><"), this.convert();
                        var t = this.quill.getFormat(this.quill.selection.savedRange.index);
                        if (t[p.default.blotName]) {
                            var n = this.container.innerText;
                            return this.container.innerHTML = "", (new s.default).insert(n, _({}, p.default.blotName, t[p.default.blotName]))
                        }
                        var i = this.prepareMatching(),
                            r = a(i, 2),
                            o = r[0],
                            l = r[1],
                            u = E(this.container, o, l);
                        return D(u, "\n") && null == u.ops[u.ops.length - 1].attributes && (u = u.compose((new s.default).retain(u.length() - 1).delete(1))), x.log("convert", this.container.innerHTML, u), this.container.innerHTML = "", u
                    }
                }, {
                    key: "dangerouslyPasteHTML",
                    value: function(e, t) {
                        var n = arguments.length > 2 && void 0 !== arguments[2] ? arguments[2] : u.default.sources.API;
                        if ("string" == typeof e) this.quill.setContents(this.convert(e), t), this.quill.setSelection(0, u.default.sources.SILENT);
                        else {
                            var i = this.convert(t);
                            this.quill.updateContents((new s.default).retain(e).concat(i), n), this.quill.setSelection(e + i.length(), u.default.sources.SILENT)
                        }
                    }
                }, {
                    key: "onPaste",
                    value: function(e) {
                        var t = this;
                        if (!e.defaultPrevented && this.quill.isEnabled()) {
                            var n = this.quill.getSelection(),
                                i = (new s.default).retain(n.index),
                                a = this.quill.scrollingContainer.scrollTop;
                            this.container.focus(), this.quill.selection.update(u.default.sources.SILENT), setTimeout((function() {
                                i = i.concat(t.convert()).delete(n.length), t.quill.updateContents(i, u.default.sources.USER), t.quill.setSelection(i.length() - n.length, u.default.sources.SILENT), t.quill.scrollingContainer.scrollTop = a, t.quill.focus()
                            }), 1)
                        }
                    }
                }, {
                    key: "prepareMatching",
                    value: function() {
                        var e = this,
                            t = [],
                            n = [];
                        return this.matchers.forEach((function(i) {
                            var r = a(i, 2),
                                o = r[0],
                                s = r[1];
                            switch (o) {
                                case Node.TEXT_NODE:
                                    n.push(s);
                                    break;
                                case Node.ELEMENT_NODE:
                                    t.push(s);
                                    break;
                                default:
                                    [].forEach.call(e.container.querySelectorAll(o), (function(e) {
                                        e[w] = e[w] || [], e[w].push(s)
                                    }))
                            }
                        })), [t, n]
                    }
                }]), t
            }(d.default);

        function T(e, t, n) {
            return "object" === (void 0 === t ? "undefined" : i(t)) ? Object.keys(t).reduce((function(e, n) {
                return T(e, n, t[n])
            }), e) : e.reduce((function(e, i) {
                return i.attributes && i.attributes[t] ? e.push(i) : e.insert(i.insert, (0, o.default)({}, _({}, t, n), i.attributes))
            }), new s.default)
        }

        function A(e) {
            if (e.nodeType !== Node.ELEMENT_NODE) return {};
            var t = "__ql-computed-style";
            return e[t] || (e[t] = window.getComputedStyle(e))
        }

        function D(e, t) {
            for (var n = "", i = e.ops.length - 1; i >= 0 && n.length < t.length; --i) {
                var a = e.ops[i];
                if ("string" != typeof a.insert) break;
                n = a.insert + n
            }
            return n.slice(-1 * t.length) === t
        }

        function C(e) {
            if (0 === e.childNodes.length) return !1;
            var t = A(e);
            return ["block", "list-item"].indexOf(t.display) > -1
        }

        function E(e, t, n) {
            return e.nodeType === e.TEXT_NODE ? n.reduce((function(t, n) {
                return n(e, t)
            }), new s.default) : e.nodeType === e.ELEMENT_NODE ? [].reduce.call(e.childNodes || [], (function(i, a) {
                var r = E(a, t, n);
                return a.nodeType === e.ELEMENT_NODE && (r = t.reduce((function(e, t) {
                    return t(a, e)
                }), r), r = (a[w] || []).reduce((function(e, t) {
                    return t(a, e)
                }), r)), i.concat(r)
            }), new s.default) : new s.default
        }

        function O(e, t, n) {
            return T(n, e, !0)
        }

        function Y(e, t) {
            var n = l.default.Attributor.Attribute.keys(e),
                i = l.default.Attributor.Class.keys(e),
                a = l.default.Attributor.Style.keys(e),
                r = {};
            return n.concat(i).concat(a).forEach((function(t) {
                var n = l.default.query(t, l.default.Scope.ATTRIBUTE);
                null != n && (r[n.attrName] = n.value(e), r[n.attrName]) || (null == (n = M[t]) || n.attrName !== t && n.keyName !== t || (r[n.attrName] = n.value(e) || void 0), null == (n = L[t]) || n.attrName !== t && n.keyName !== t || (n = L[t], r[n.attrName] = n.value(e) || void 0))
            })), Object.keys(r).length > 0 && (t = T(t, r)), t
        }

        function P(e, t) {
            var n = l.default.query(e);
            if (null == n) return t;
            if (n.prototype instanceof l.default.Embed) {
                var i = {},
                    a = n.value(e);
                null != a && (i[n.blotName] = a, t = (new s.default).insert(i, n.formats(e)))
            } else "function" == typeof n.formats && (t = T(t, n.blotName, n.formats(e)));
            return t
        }

        function I(e, t) {
            return D(t, "\n") || (C(e) || t.length() > 0 && e.nextSibling && C(e.nextSibling)) && t.insert("\n"), t
        }

        function j(e, t) {
            if (C(e) && null != e.nextElementSibling && !D(t, "\n\n")) {
                var n = e.offsetHeight + parseFloat(A(e).marginTop) + parseFloat(A(e).marginBottom);
                e.nextElementSibling.offsetTop > e.offsetTop + 1.5 * n && t.insert("\n")
            }
            return t
        }

        function N(e, t) {
            var n = e.data;
            if ("O:P" === e.parentNode.tagName) return t.insert(n.trim());
            if (0 === n.trim().length && e.parentNode.classList.contains("ql-clipboard")) return t;
            if (!A(e.parentNode).whiteSpace.startsWith("pre")) {
                var i = function(e, t) {
                    return (t = t.replace(/[^\u00a0]/g, "")).length < 1 && e ? " " : t
                };
                n = (n = n.replace(/\r\n/g, " ").replace(/\n/g, " ")).replace(/\s\s+/g, i.bind(i, !0)), (null == e.previousSibling && C(e.parentNode) || null != e.previousSibling && C(e.previousSibling)) && (n = n.replace(/^\s+/, i.bind(i, !1))), (null == e.nextSibling && C(e.parentNode) || null != e.nextSibling && C(e.nextSibling)) && (n = n.replace(/\s+$/, i.bind(i, !1)))
            }
            return t.insert(n)
        }
        S.DEFAULTS = {
            matchers: [],
            matchVisual: !0
        }, t.default = S, t.matchAttributor = Y, t.matchBlot = P, t.matchNewline = I, t.matchSpacing = j, t.matchText = N
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i, a = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            r = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            o = n(6);

        function s(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function l(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }
        var u = function(e) {
            function t() {
                return s(this, t), l(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
            }
            return function(e, t) {
                if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                e.prototype = Object.create(t && t.prototype, {
                    constructor: {
                        value: e,
                        enumerable: !1,
                        writable: !0,
                        configurable: !0
                    }
                }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
            }(t, e), a(t, [{
                key: "optimize",
                value: function(e) {
                    r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "optimize", this).call(this, e), this.domNode.tagName !== this.statics.tagName[0] && this.replaceWith(this.statics.blotName)
                }
            }], [{
                key: "create",
                value: function() {
                    return r(t.__proto__ || Object.getPrototypeOf(t), "create", this).call(this)
                }
            }, {
                key: "formats",
                value: function() {
                    return !0
                }
            }]), t
        }(((i = o) && i.__esModule ? i : {
            default: i
        }).default);
        u.blotName = "bold", u.tagName = ["STRONG", "B"], t.default = u
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.addControls = t.default = void 0;
        var i = function(e, t) {
                if (Array.isArray(e)) return e;
                if (Symbol.iterator in Object(e)) return function(e, t) {
                    var n = [],
                        i = !0,
                        a = !1,
                        r = void 0;
                    try {
                        for (var o, s = e[Symbol.iterator](); !(i = (o = s.next()).done) && (n.push(o.value), !t || n.length !== t); i = !0);
                    } catch (e) {
                        a = !0, r = e
                    } finally {
                        try {
                            !i && s.return && s.return()
                        } finally {
                            if (a) throw r
                        }
                    }
                    return n
                }(e, t);
                throw new TypeError("Invalid attempt to destructure non-iterable instance")
            },
            a = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            r = c(n(2)),
            o = c(n(0)),
            s = c(n(5)),
            l = c(n(10)),
            u = c(n(9));

        function c(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }

        function d(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }
        var h = (0, l.default)("quill:toolbar"),
            f = function(e) {
                function t(e, n) {
                    ! function(e, t) {
                        if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
                    }(this, t);
                    var a, r = d(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this, e, n));
                    if (Array.isArray(r.options.container)) {
                        var o = document.createElement("div");
                        m(o, r.options.container), e.container.parentNode.insertBefore(o, e.container), r.container = o
                    } else "string" == typeof r.options.container ? r.container = document.querySelector(r.options.container) : r.container = r.options.container;
                    return r.container instanceof HTMLElement ? (r.container.classList.add("ql-toolbar"), r.controls = [], r.handlers = {}, Object.keys(r.options.handlers).forEach((function(e) {
                        r.addHandler(e, r.options.handlers[e])
                    })), [].forEach.call(r.container.querySelectorAll("button, select"), (function(e) {
                        r.attach(e)
                    })), r.quill.on(s.default.events.EDITOR_CHANGE, (function(e, t) {
                        e === s.default.events.SELECTION_CHANGE && r.update(t)
                    })), r.quill.on(s.default.events.SCROLL_OPTIMIZE, (function() {
                        var e = r.quill.selection.getRange(),
                            t = i(e, 1)[0];
                        r.update(t)
                    })), r) : (a = h.error("Container required for toolbar", r.options), d(r, a))
                }
                return function(e, t) {
                    if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                    e.prototype = Object.create(t && t.prototype, {
                        constructor: {
                            value: e,
                            enumerable: !1,
                            writable: !0,
                            configurable: !0
                        }
                    }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
                }(t, e), a(t, [{
                    key: "addHandler",
                    value: function(e, t) {
                        this.handlers[e] = t
                    }
                }, {
                    key: "attach",
                    value: function(e) {
                        var t = this,
                            n = [].find.call(e.classList, (function(e) {
                                return 0 === e.indexOf("ql-")
                            }));
                        if (n) {
                            if (n = n.slice("ql-".length), "BUTTON" === e.tagName && e.setAttribute("type", "button"), null == this.handlers[n]) {
                                if (null != this.quill.scroll.whitelist && null == this.quill.scroll.whitelist[n]) return void h.warn("ignoring attaching to disabled format", n, e);
                                if (null == o.default.query(n)) return void h.warn("ignoring attaching to nonexistent format", n, e)
                            }
                            var a = "SELECT" === e.tagName ? "change" : "click";
                            e.addEventListener(a, (function(a) {
                                var l = void 0;
                                if ("SELECT" === e.tagName) {
                                    if (e.selectedIndex < 0) return;
                                    var u = e.options[e.selectedIndex];
                                    l = !u.hasAttribute("selected") && (u.value || !1)
                                } else l = !e.classList.contains("ql-active") && (e.value || !e.hasAttribute("value")), a.preventDefault();
                                t.quill.focus();
                                var c = t.quill.selection.getRange(),
                                    d = i(c, 1)[0];
                                if (null != t.handlers[n]) t.handlers[n].call(t, l);
                                else if (o.default.query(n).prototype instanceof o.default.Embed) {
                                    if (!(l = prompt("Enter " + n))) return;
                                    t.quill.updateContents((new r.default).retain(d.index).delete(d.length).insert(function(e, t, n) {
                                        return t in e ? Object.defineProperty(e, t, {
                                            value: n,
                                            enumerable: !0,
                                            configurable: !0,
                                            writable: !0
                                        }) : e[t] = n, e
                                    }({}, n, l)), s.default.sources.USER)
                                } else t.quill.format(n, l, s.default.sources.USER);
                                t.update(d)
                            })), this.controls.push([n, e])
                        }
                    }
                }, {
                    key: "update",
                    value: function(e) {
                        var t = null == e ? {} : this.quill.getFormat(e);
                        this.controls.forEach((function(n) {
                            var a = i(n, 2),
                                r = a[0],
                                o = a[1];
                            if ("SELECT" === o.tagName) {
                                var s = void 0;
                                if (null == e) s = null;
                                else if (null == t[r]) s = o.querySelector("option[selected]");
                                else if (!Array.isArray(t[r])) {
                                    var l = t[r];
                                    "string" == typeof l && (l = l.replace(/\"/g, '\\"')), s = o.querySelector('option[value="' + l + '"]')
                                }
                                null == s ? (o.value = "", o.selectedIndex = -1) : s.selected = !0
                            } else if (null == e) o.classList.remove("ql-active");
                            else if (o.hasAttribute("value")) {
                                var u = t[r] === o.getAttribute("value") || null != t[r] && t[r].toString() === o.getAttribute("value") || null == t[r] && !o.getAttribute("value");
                                o.classList.toggle("ql-active", u)
                            } else o.classList.toggle("ql-active", null != t[r])
                        }))
                    }
                }]), t
            }(u.default);

        function p(e, t, n) {
            var i = document.createElement("button");
            i.setAttribute("type", "button"), i.classList.add("ql-" + t), null != n && (i.value = n), e.appendChild(i)
        }

        function m(e, t) {
            Array.isArray(t[0]) || (t = [t]), t.forEach((function(t) {
                var n = document.createElement("span");
                n.classList.add("ql-formats"), t.forEach((function(e) {
                    if ("string" == typeof e) p(n, e);
                    else {
                        var t = Object.keys(e)[0],
                            i = e[t];
                        Array.isArray(i) ? function(e, t, n) {
                            var i = document.createElement("select");
                            i.classList.add("ql-" + t), n.forEach((function(e) {
                                var t = document.createElement("option");
                                !1 !== e ? t.setAttribute("value", e) : t.setAttribute("selected", "selected"), i.appendChild(t)
                            })), e.appendChild(i)
                        }(n, t, i) : p(n, t, i)
                    }
                })), e.appendChild(n)
            }))
        }
        f.DEFAULTS = {}, f.DEFAULTS = {
            container: null,
            handlers: {
                clean: function() {
                    var e = this,
                        t = this.quill.getSelection();
                    if (null != t)
                        if (0 == t.length) {
                            var n = this.quill.getFormat();
                            Object.keys(n).forEach((function(t) {
                                null != o.default.query(t, o.default.Scope.INLINE) && e.quill.format(t, !1)
                            }))
                        } else this.quill.removeFormat(t, s.default.sources.USER)
                },
                direction: function(e) {
                    var t = this.quill.getFormat().align;
                    "rtl" === e && null == t ? this.quill.format("align", "right", s.default.sources.USER) : e || "right" !== t || this.quill.format("align", !1, s.default.sources.USER), this.quill.format("direction", e, s.default.sources.USER)
                },
                indent: function(e) {
                    var t = this.quill.getSelection(),
                        n = this.quill.getFormat(t),
                        i = parseInt(n.indent || 0);
                    if ("+1" === e || "-1" === e) {
                        var a = "+1" === e ? 1 : -1;
                        "rtl" === n.direction && (a *= -1), this.quill.format("indent", i + a, s.default.sources.USER)
                    }
                },
                link: function(e) {
                    !0 === e && (e = prompt("Enter link URL:")), this.quill.format("link", e, s.default.sources.USER)
                },
                list: function(e) {
                    var t = this.quill.getSelection(),
                        n = this.quill.getFormat(t);
                    "check" === e ? "checked" === n.list || "unchecked" === n.list ? this.quill.format("list", !1, s.default.sources.USER) : this.quill.format("list", "unchecked", s.default.sources.USER) : this.quill.format("list", e, s.default.sources.USER)
                }
            }
        }, t.default = f, t.addControls = m
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <polyline class="ql-even ql-stroke" points="5 7 3 9 5 11"></polyline> <polyline class="ql-even ql-stroke" points="13 7 15 9 13 11"></polyline> <line class=ql-stroke x1=10 x2=8 y1=5 y2=13></line> </svg>'
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i, a = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            r = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            o = n(28);
        var s = function(e) {
            function t(e, n) {
                ! function(e, t) {
                    if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
                }(this, t);
                var i = function(e, t) {
                    if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
                    return !t || "object" != typeof t && "function" != typeof t ? e : t
                }(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this, e));
                return i.label.innerHTML = n, i.container.classList.add("ql-color-picker"), [].slice.call(i.container.querySelectorAll(".ql-picker-item"), 0, 7).forEach((function(e) {
                    e.classList.add("ql-primary")
                })), i
            }
            return function(e, t) {
                if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                e.prototype = Object.create(t && t.prototype, {
                    constructor: {
                        value: e,
                        enumerable: !1,
                        writable: !0,
                        configurable: !0
                    }
                }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
            }(t, e), a(t, [{
                key: "buildItem",
                value: function(e) {
                    var n = r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "buildItem", this).call(this, e);
                    return n.style.backgroundColor = e.getAttribute("value") || "", n
                }
            }, {
                key: "selectItem",
                value: function(e, n) {
                    r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "selectItem", this).call(this, e, n);
                    var i = this.label.querySelector(".ql-color-label"),
                        a = e && e.getAttribute("data-value") || "";
                    i && ("line" === i.tagName ? i.style.stroke = a : i.style.fill = a)
                }
            }]), t
        }(((i = o) && i.__esModule ? i : {
            default: i
        }).default);
        t.default = s
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i, a = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            r = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            o = n(28);
        var s = function(e) {
            function t(e, n) {
                ! function(e, t) {
                    if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
                }(this, t);
                var i = function(e, t) {
                    if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
                    return !t || "object" != typeof t && "function" != typeof t ? e : t
                }(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this, e));
                return i.container.classList.add("ql-icon-picker"), [].forEach.call(i.container.querySelectorAll(".ql-picker-item"), (function(e) {
                    e.innerHTML = n[e.getAttribute("data-value") || ""]
                })), i.defaultItem = i.container.querySelector(".ql-selected"), i.selectItem(i.defaultItem), i
            }
            return function(e, t) {
                if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                e.prototype = Object.create(t && t.prototype, {
                    constructor: {
                        value: e,
                        enumerable: !1,
                        writable: !0,
                        configurable: !0
                    }
                }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
            }(t, e), a(t, [{
                key: "selectItem",
                value: function(e, n) {
                    r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "selectItem", this).call(this, e, n), e = e || this.defaultItem, this.label.innerHTML = e.innerHTML
                }
            }]), t
        }(((i = o) && i.__esModule ? i : {
            default: i
        }).default);
        t.default = s
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i = function() {
            function e(e, t) {
                for (var n = 0; n < t.length; n++) {
                    var i = t[n];
                    i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                }
            }
            return function(t, n, i) {
                return n && e(t.prototype, n), i && e(t, i), t
            }
        }();
        var a = function() {
            function e(t, n) {
                var i = this;
                ! function(e, t) {
                    if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
                }(this, e), this.quill = t, this.boundsContainer = n || document.body, this.root = t.addContainer("ql-tooltip"), this.root.innerHTML = this.constructor.TEMPLATE, this.quill.root === this.quill.scrollingContainer && this.quill.root.addEventListener("scroll", (function() {
                    i.root.style.marginTop = -1 * i.quill.root.scrollTop + "px"
                })), this.hide()
            }
            return i(e, [{
                key: "hide",
                value: function() {
                    this.root.classList.add("ql-hidden")
                }
            }, {
                key: "position",
                value: function(e) {
                    var t = e.left + e.width / 2 - this.root.offsetWidth / 2,
                        n = e.bottom + this.quill.root.scrollTop;
                    this.root.style.left = t + "px", this.root.style.top = n + "px", this.root.classList.remove("ql-flip");
                    var i = this.boundsContainer.getBoundingClientRect(),
                        a = this.root.getBoundingClientRect(),
                        r = 0;
                    if (a.right > i.right && (r = i.right - a.right, this.root.style.left = t + r + "px"), a.left < i.left && (r = i.left - a.left, this.root.style.left = t + r + "px"), a.bottom > i.bottom) {
                        var o = a.bottom - a.top,
                            s = e.bottom - e.top + o;
                        this.root.style.top = n - s + "px", this.root.classList.add("ql-flip")
                    }
                    return r
                }
            }, {
                key: "show",
                value: function() {
                    this.root.classList.remove("ql-editing"), this.root.classList.remove("ql-hidden")
                }
            }]), e
        }();
        t.default = a
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i = function(e, t) {
                if (Array.isArray(e)) return e;
                if (Symbol.iterator in Object(e)) return function(e, t) {
                    var n = [],
                        i = !0,
                        a = !1,
                        r = void 0;
                    try {
                        for (var o, s = e[Symbol.iterator](); !(i = (o = s.next()).done) && (n.push(o.value), !t || n.length !== t); i = !0);
                    } catch (e) {
                        a = !0, r = e
                    } finally {
                        try {
                            !i && s.return && s.return()
                        } finally {
                            if (a) throw r
                        }
                    }
                    return n
                }(e, t);
                throw new TypeError("Invalid attempt to destructure non-iterable instance")
            },
            a = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            r = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            o = f(n(3)),
            s = f(n(8)),
            l = n(43),
            u = f(l),
            c = f(n(27)),
            d = n(15),
            h = f(n(41));

        function f(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }

        function p(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function m(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }

        function g(e, t) {
            if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
            e.prototype = Object.create(t && t.prototype, {
                constructor: {
                    value: e,
                    enumerable: !1,
                    writable: !0,
                    configurable: !0
                }
            }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
        }
        var v = [
                [{
                    header: ["1", "2", "3", !1]
                }],
                ["bold", "italic", "underline", "link"],
                [{
                    list: "ordered"
                }, {
                    list: "bullet"
                }],
                ["clean"]
            ],
            y = function(e) {
                function t(e, n) {
                    p(this, t), null != n.modules.toolbar && null == n.modules.toolbar.container && (n.modules.toolbar.container = v);
                    var i = m(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this, e, n));
                    return i.quill.container.classList.add("ql-snow"), i
                }
                return g(t, e), r(t, [{
                    key: "extendToolbar",
                    value: function(e) {
                        e.container.classList.add("ql-snow"), this.buildButtons([].slice.call(e.container.querySelectorAll("button")), h.default), this.buildPickers([].slice.call(e.container.querySelectorAll("select")), h.default), this.tooltip = new b(this.quill, this.options.bounds), e.container.querySelector(".ql-link") && this.quill.keyboard.addBinding({
                            key: "K",
                            shortKey: !0
                        }, (function(t, n) {
                            e.handlers.link.call(e, !n.format.link)
                        }))
                    }
                }]), t
            }(u.default);
        y.DEFAULTS = (0, o.default)(!0, {}, u.default.DEFAULTS, {
            modules: {
                toolbar: {
                    handlers: {
                        link: function(e) {
                            if (e) {
                                var t = this.quill.getSelection();
                                if (null == t || 0 == t.length) return;
                                var n = this.quill.getText(t);
                                /^\S+@\S+\.\S+$/.test(n) && 0 !== n.indexOf("mailto:") && (n = "mailto:" + n), this.quill.theme.tooltip.edit("link", n)
                            } else this.quill.format("link", !1)
                        }
                    }
                }
            }
        });
        var b = function(e) {
            function t(e, n) {
                p(this, t);
                var i = m(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this, e, n));
                return i.preview = i.root.querySelector("a.ql-preview"), i
            }
            return g(t, e), r(t, [{
                key: "listen",
                value: function() {
                    var e = this;
                    a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "listen", this).call(this), this.root.querySelector("a.ql-action").addEventListener("click", (function(t) {
                        e.root.classList.contains("ql-editing") ? e.save() : e.edit("link", e.preview.textContent), t.preventDefault()
                    })), this.root.querySelector("a.ql-remove").addEventListener("click", (function(t) {
                        if (null != e.linkRange) {
                            var n = e.linkRange;
                            e.restoreFocus(), e.quill.formatText(n, "link", !1, s.default.sources.USER), delete e.linkRange
                        }
                        t.preventDefault(), e.hide()
                    })), this.quill.on(s.default.events.SELECTION_CHANGE, (function(t, n, a) {
                        if (null != t) {
                            if (0 === t.length && a === s.default.sources.USER) {
                                var r = e.quill.scroll.descendant(c.default, t.index),
                                    o = i(r, 2),
                                    l = o[0],
                                    u = o[1];
                                if (null != l) {
                                    e.linkRange = new d.Range(t.index - u, l.length());
                                    var h = c.default.formats(l.domNode);
                                    return e.preview.textContent = h, e.preview.setAttribute("href", h), e.show(), void e.position(e.quill.getBounds(e.linkRange))
                                }
                            } else delete e.linkRange;
                            e.hide()
                        }
                    }))
                }
            }, {
                key: "show",
                value: function() {
                    a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "show", this).call(this), this.root.removeAttribute("data-mode")
                }
            }]), t
        }(l.BaseTooltip);
        b.TEMPLATE = ['<a class="ql-preview" rel="noopener noreferrer" target="_blank" href="about:blank"></a>', '<input type="text" data-formula="e=mc^2" data-link="https://quilljs.com" data-video="Embed URL">', '<a class="ql-action"></a>', '<a class="ql-remove"></a>'].join(""), t.default = y
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i = I(n(29)),
            a = n(36),
            r = n(38),
            o = n(64),
            s = I(n(65)),
            l = I(n(66)),
            u = n(67),
            c = I(u),
            d = n(37),
            h = n(26),
            f = n(39),
            p = n(40),
            m = I(n(56)),
            g = I(n(68)),
            v = I(n(27)),
            y = I(n(69)),
            b = I(n(70)),
            _ = I(n(71)),
            x = I(n(72)),
            w = I(n(73)),
            k = n(13),
            M = I(k),
            L = I(n(74)),
            S = I(n(75)),
            T = I(n(57)),
            A = I(n(41)),
            D = I(n(28)),
            C = I(n(59)),
            E = I(n(60)),
            O = I(n(61)),
            Y = I(n(108)),
            P = I(n(62));

        function I(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }
        i.default.register({
            "attributors/attribute/direction": r.DirectionAttribute,
            "attributors/class/align": a.AlignClass,
            "attributors/class/background": d.BackgroundClass,
            "attributors/class/color": h.ColorClass,
            "attributors/class/direction": r.DirectionClass,
            "attributors/class/font": f.FontClass,
            "attributors/class/size": p.SizeClass,
            "attributors/style/align": a.AlignStyle,
            "attributors/style/background": d.BackgroundStyle,
            "attributors/style/color": h.ColorStyle,
            "attributors/style/direction": r.DirectionStyle,
            "attributors/style/font": f.FontStyle,
            "attributors/style/size": p.SizeStyle
        }, !0), i.default.register({
            "formats/align": a.AlignClass,
            "formats/direction": r.DirectionClass,
            "formats/indent": o.IndentClass,
            "formats/background": d.BackgroundStyle,
            "formats/color": h.ColorStyle,
            "formats/font": f.FontClass,
            "formats/size": p.SizeClass,
            "formats/blockquote": s.default,
            "formats/code-block": M.default,
            "formats/header": l.default,
            "formats/list": c.default,
            "formats/bold": m.default,
            "formats/code": k.Code,
            "formats/italic": g.default,
            "formats/link": v.default,
            "formats/script": y.default,
            "formats/strike": b.default,
            "formats/underline": _.default,
            "formats/image": x.default,
            "formats/video": w.default,
            "formats/list/item": u.ListItem,
            "modules/formula": L.default,
            "modules/syntax": S.default,
            "modules/toolbar": T.default,
            "themes/bubble": Y.default,
            "themes/snow": P.default,
            "ui/icons": A.default,
            "ui/picker": D.default,
            "ui/icon-picker": E.default,
            "ui/color-picker": C.default,
            "ui/tooltip": O.default
        }, !0), t.default = i.default
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.IndentClass = void 0;
        var i, a = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            r = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            o = n(0),
            s = (i = o) && i.__esModule ? i : {
                default: i
            };

        function l(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function u(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }
        var c = new(function(e) {
            function t() {
                return l(this, t), u(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
            }
            return function(e, t) {
                if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                e.prototype = Object.create(t && t.prototype, {
                    constructor: {
                        value: e,
                        enumerable: !1,
                        writable: !0,
                        configurable: !0
                    }
                }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
            }(t, e), a(t, [{
                key: "add",
                value: function(e, n) {
                    if ("+1" === n || "-1" === n) {
                        var i = this.value(e) || 0;
                        n = "+1" === n ? i + 1 : i - 1
                    }
                    return 0 === n ? (this.remove(e), !0) : r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "add", this).call(this, e, n)
                }
            }, {
                key: "canAdd",
                value: function(e, n) {
                    return r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "canAdd", this).call(this, e, n) || r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "canAdd", this).call(this, e, parseInt(n))
                }
            }, {
                key: "value",
                value: function(e) {
                    return parseInt(r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "value", this).call(this, e)) || void 0
                }
            }]), t
        }(s.default.Attributor.Class))("indent", "ql-indent", {
            scope: s.default.Scope.BLOCK,
            whitelist: [1, 2, 3, 4, 5, 6, 7, 8]
        });
        t.IndentClass = c
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i, a = n(4);

        function r(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function o(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }
        var s = function(e) {
            function t() {
                return r(this, t), o(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
            }
            return function(e, t) {
                if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                e.prototype = Object.create(t && t.prototype, {
                    constructor: {
                        value: e,
                        enumerable: !1,
                        writable: !0,
                        configurable: !0
                    }
                }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
            }(t, e), t
        }(((i = a) && i.__esModule ? i : {
            default: i
        }).default);
        s.blotName = "blockquote", s.tagName = "blockquote", t.default = s
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i, a = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            r = n(4);

        function o(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function s(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }
        var l = function(e) {
            function t() {
                return o(this, t), s(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
            }
            return function(e, t) {
                if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                e.prototype = Object.create(t && t.prototype, {
                    constructor: {
                        value: e,
                        enumerable: !1,
                        writable: !0,
                        configurable: !0
                    }
                }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
            }(t, e), a(t, null, [{
                key: "formats",
                value: function(e) {
                    return this.tagName.indexOf(e.tagName) + 1
                }
            }]), t
        }(((i = r) && i.__esModule ? i : {
            default: i
        }).default);
        l.blotName = "header", l.tagName = ["H1", "H2", "H3", "H4", "H5", "H6"], t.default = l
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.default = t.ListItem = void 0;
        var i = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            a = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            r = l(n(0)),
            o = l(n(4)),
            s = l(n(25));

        function l(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }

        function u(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function c(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }

        function d(e, t) {
            if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
            e.prototype = Object.create(t && t.prototype, {
                constructor: {
                    value: e,
                    enumerable: !1,
                    writable: !0,
                    configurable: !0
                }
            }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
        }
        var h = function(e) {
            function t() {
                return u(this, t), c(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
            }
            return d(t, e), i(t, [{
                key: "format",
                value: function(e, n) {
                    e !== f.blotName || n ? a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "format", this).call(this, e, n) : this.replaceWith(r.default.create(this.statics.scope))
                }
            }, {
                key: "remove",
                value: function() {
                    null == this.prev && null == this.next ? this.parent.remove() : a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "remove", this).call(this)
                }
            }, {
                key: "replaceWith",
                value: function(e, n) {
                    return this.parent.isolate(this.offset(this.parent), this.length()), e === this.parent.statics.blotName ? (this.parent.replaceWith(e, n), this) : (this.parent.unwrap(), a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "replaceWith", this).call(this, e, n))
                }
            }], [{
                key: "formats",
                value: function(e) {
                    return e.tagName === this.tagName ? void 0 : a(t.__proto__ || Object.getPrototypeOf(t), "formats", this).call(this, e)
                }
            }]), t
        }(o.default);
        h.blotName = "list-item", h.tagName = "LI";
        var f = function(e) {
            function t(e) {
                u(this, t);
                var n = c(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this, e)),
                    i = function(t) {
                        if (t.target.parentNode === e) {
                            var i = n.statics.formats(e),
                                a = r.default.find(t.target);
                            "checked" === i ? a.format("list", "unchecked") : "unchecked" === i && a.format("list", "checked")
                        }
                    };
                return e.addEventListener("touchstart", i), e.addEventListener("mousedown", i), n
            }
            return d(t, e), i(t, null, [{
                key: "create",
                value: function(e) {
                    var n = "ordered" === e ? "OL" : "UL",
                        i = a(t.__proto__ || Object.getPrototypeOf(t), "create", this).call(this, n);
                    return "checked" !== e && "unchecked" !== e || i.setAttribute("data-checked", "checked" === e), i
                }
            }, {
                key: "formats",
                value: function(e) {
                    return "OL" === e.tagName ? "ordered" : "UL" === e.tagName ? e.hasAttribute("data-checked") ? "true" === e.getAttribute("data-checked") ? "checked" : "unchecked" : "bullet" : void 0
                }
            }]), i(t, [{
                key: "format",
                value: function(e, t) {
                    this.children.length > 0 && this.children.tail.format(e, t)
                }
            }, {
                key: "formats",
                value: function() {
                    return e = {}, t = this.statics.blotName, n = this.statics.formats(this.domNode), t in e ? Object.defineProperty(e, t, {
                        value: n,
                        enumerable: !0,
                        configurable: !0,
                        writable: !0
                    }) : e[t] = n, e;
                    var e, t, n
                }
            }, {
                key: "insertBefore",
                value: function(e, n) {
                    if (e instanceof h) a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "insertBefore", this).call(this, e, n);
                    else {
                        var i = null == n ? this.length() : n.offset(this),
                            r = this.split(i);
                        r.parent.insertBefore(e, r)
                    }
                }
            }, {
                key: "optimize",
                value: function(e) {
                    a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "optimize", this).call(this, e);
                    var n = this.next;
                    null != n && n.prev === this && n.statics.blotName === this.statics.blotName && n.domNode.tagName === this.domNode.tagName && n.domNode.getAttribute("data-checked") === this.domNode.getAttribute("data-checked") && (n.moveChildren(this), n.remove())
                }
            }, {
                key: "replace",
                value: function(e) {
                    if (e.statics.blotName !== this.statics.blotName) {
                        var n = r.default.create(this.statics.defaultChild);
                        e.moveChildren(n), this.appendChild(n)
                    }
                    a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "replace", this).call(this, e)
                }
            }]), t
        }(s.default);
        f.blotName = "list", f.scope = r.default.Scope.BLOCK_BLOT, f.tagName = ["OL", "UL"], f.defaultChild = "list-item", f.allowedChildren = [h], t.ListItem = h, t.default = f
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i, a = n(56);

        function r(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function o(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }
        var s = function(e) {
            function t() {
                return r(this, t), o(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
            }
            return function(e, t) {
                if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                e.prototype = Object.create(t && t.prototype, {
                    constructor: {
                        value: e,
                        enumerable: !1,
                        writable: !0,
                        configurable: !0
                    }
                }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
            }(t, e), t
        }(((i = a) && i.__esModule ? i : {
            default: i
        }).default);
        s.blotName = "italic", s.tagName = ["EM", "I"], t.default = s
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i, a = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            r = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            o = n(6);

        function s(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function l(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }
        var u = function(e) {
            function t() {
                return s(this, t), l(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
            }
            return function(e, t) {
                if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                e.prototype = Object.create(t && t.prototype, {
                    constructor: {
                        value: e,
                        enumerable: !1,
                        writable: !0,
                        configurable: !0
                    }
                }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
            }(t, e), a(t, null, [{
                key: "create",
                value: function(e) {
                    return "super" === e ? document.createElement("sup") : "sub" === e ? document.createElement("sub") : r(t.__proto__ || Object.getPrototypeOf(t), "create", this).call(this, e)
                }
            }, {
                key: "formats",
                value: function(e) {
                    return "SUB" === e.tagName ? "sub" : "SUP" === e.tagName ? "super" : void 0
                }
            }]), t
        }(((i = o) && i.__esModule ? i : {
            default: i
        }).default);
        u.blotName = "script", u.tagName = ["SUB", "SUP"], t.default = u
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i, a = n(6);

        function r(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function o(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }
        var s = function(e) {
            function t() {
                return r(this, t), o(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
            }
            return function(e, t) {
                if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                e.prototype = Object.create(t && t.prototype, {
                    constructor: {
                        value: e,
                        enumerable: !1,
                        writable: !0,
                        configurable: !0
                    }
                }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
            }(t, e), t
        }(((i = a) && i.__esModule ? i : {
            default: i
        }).default);
        s.blotName = "strike", s.tagName = "S", t.default = s
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i, a = n(6);

        function r(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function o(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }
        var s = function(e) {
            function t() {
                return r(this, t), o(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
            }
            return function(e, t) {
                if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                e.prototype = Object.create(t && t.prototype, {
                    constructor: {
                        value: e,
                        enumerable: !1,
                        writable: !0,
                        configurable: !0
                    }
                }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
            }(t, e), t
        }(((i = a) && i.__esModule ? i : {
            default: i
        }).default);
        s.blotName = "underline", s.tagName = "U", t.default = s
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i, a = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            r = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            o = n(0),
            s = (i = o) && i.__esModule ? i : {
                default: i
            },
            l = n(27);

        function u(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function c(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }
        var d = ["alt", "height", "width"],
            h = function(e) {
                function t() {
                    return u(this, t), c(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
                }
                return function(e, t) {
                    if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                    e.prototype = Object.create(t && t.prototype, {
                        constructor: {
                            value: e,
                            enumerable: !1,
                            writable: !0,
                            configurable: !0
                        }
                    }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
                }(t, e), a(t, [{
                    key: "format",
                    value: function(e, n) {
                        d.indexOf(e) > -1 ? n ? this.domNode.setAttribute(e, n) : this.domNode.removeAttribute(e) : r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "format", this).call(this, e, n)
                    }
                }], [{
                    key: "create",
                    value: function(e) {
                        var n = r(t.__proto__ || Object.getPrototypeOf(t), "create", this).call(this, e);
                        return "string" == typeof e && n.setAttribute("src", this.sanitize(e)), n
                    }
                }, {
                    key: "formats",
                    value: function(e) {
                        return d.reduce((function(t, n) {
                            return e.hasAttribute(n) && (t[n] = e.getAttribute(n)), t
                        }), {})
                    }
                }, {
                    key: "match",
                    value: function(e) {
                        return /\.(jpe?g|gif|png)$/.test(e) || /^data:image\/.+;base64/.test(e)
                    }
                }, {
                    key: "sanitize",
                    value: function(e) {
                        return (0, l.sanitize)(e, ["http", "https", "data"]) ? e : "//:0"
                    }
                }, {
                    key: "value",
                    value: function(e) {
                        return e.getAttribute("src")
                    }
                }]), t
            }(s.default.Embed);
        h.blotName = "image", h.tagName = "IMG", t.default = h
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        });
        var i, a = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            r = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            o = n(4),
            s = n(27),
            l = (i = s) && i.__esModule ? i : {
                default: i
            };

        function u(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function c(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }
        var d = ["height", "width"],
            h = function(e) {
                function t() {
                    return u(this, t), c(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
                }
                return function(e, t) {
                    if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
                    e.prototype = Object.create(t && t.prototype, {
                        constructor: {
                            value: e,
                            enumerable: !1,
                            writable: !0,
                            configurable: !0
                        }
                    }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
                }(t, e), a(t, [{
                    key: "format",
                    value: function(e, n) {
                        d.indexOf(e) > -1 ? n ? this.domNode.setAttribute(e, n) : this.domNode.removeAttribute(e) : r(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "format", this).call(this, e, n)
                    }
                }], [{
                    key: "create",
                    value: function(e) {
                        var n = r(t.__proto__ || Object.getPrototypeOf(t), "create", this).call(this, e);
                        return n.setAttribute("frameborder", "0"), n.setAttribute("allowfullscreen", !0), n.setAttribute("src", this.sanitize(e)), n
                    }
                }, {
                    key: "formats",
                    value: function(e) {
                        return d.reduce((function(t, n) {
                            return e.hasAttribute(n) && (t[n] = e.getAttribute(n)), t
                        }), {})
                    }
                }, {
                    key: "sanitize",
                    value: function(e) {
                        return l.default.sanitize(e)
                    }
                }, {
                    key: "value",
                    value: function(e) {
                        return e.getAttribute("src")
                    }
                }]), t
            }(o.BlockEmbed);
        h.blotName = "video", h.className = "ql-video", h.tagName = "IFRAME", t.default = h
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.default = t.FormulaBlot = void 0;
        var i = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            a = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            r = l(n(35)),
            o = l(n(5)),
            s = l(n(9));

        function l(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }

        function u(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function c(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }

        function d(e, t) {
            if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
            e.prototype = Object.create(t && t.prototype, {
                constructor: {
                    value: e,
                    enumerable: !1,
                    writable: !0,
                    configurable: !0
                }
            }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
        }
        var h = function(e) {
            function t() {
                return u(this, t), c(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
            }
            return d(t, e), i(t, null, [{
                key: "create",
                value: function(e) {
                    var n = a(t.__proto__ || Object.getPrototypeOf(t), "create", this).call(this, e);
                    return "string" == typeof e && (window.katex.render(e, n, {
                        throwOnError: !1,
                        errorColor: "#f00"
                    }), n.setAttribute("data-value", e)), n
                }
            }, {
                key: "value",
                value: function(e) {
                    return e.getAttribute("data-value")
                }
            }]), t
        }(r.default);
        h.blotName = "formula", h.className = "ql-formula", h.tagName = "SPAN";
        var f = function(e) {
            function t() {
                u(this, t);
                var e = c(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this));
                if (null == window.katex) throw new Error("Formula module requires KaTeX.");
                return e
            }
            return d(t, e), i(t, null, [{
                key: "register",
                value: function() {
                    o.default.register(h, !0)
                }
            }]), t
        }(s.default);
        t.FormulaBlot = h, t.default = f
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.default = t.CodeToken = t.CodeBlock = void 0;
        var i = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            a = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            r = l(n(0)),
            o = l(n(5)),
            s = l(n(9));

        function l(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }

        function u(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function c(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }

        function d(e, t) {
            if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
            e.prototype = Object.create(t && t.prototype, {
                constructor: {
                    value: e,
                    enumerable: !1,
                    writable: !0,
                    configurable: !0
                }
            }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
        }
        var h = function(e) {
            function t() {
                return u(this, t), c(this, (t.__proto__ || Object.getPrototypeOf(t)).apply(this, arguments))
            }
            return d(t, e), i(t, [{
                key: "replaceWith",
                value: function(e) {
                    this.domNode.textContent = this.domNode.textContent, this.attach(), a(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "replaceWith", this).call(this, e)
                }
            }, {
                key: "highlight",
                value: function(e) {
                    var t = this.domNode.textContent;
                    this.cachedText !== t && ((t.trim().length > 0 || null == this.cachedText) && (this.domNode.innerHTML = e(t), this.domNode.normalize(), this.attach()), this.cachedText = t)
                }
            }]), t
        }(l(n(13)).default);
        h.className = "ql-syntax";
        var f = new r.default.Attributor.Class("token", "hljs", {
                scope: r.default.Scope.INLINE
            }),
            p = function(e) {
                function t(e, n) {
                    u(this, t);
                    var i = c(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this, e, n));
                    if ("function" != typeof i.options.highlight) throw new Error("Syntax module requires highlight.js. Please include the library on the page before Quill.");
                    var a = null;
                    return i.quill.on(o.default.events.SCROLL_OPTIMIZE, (function() {
                        clearTimeout(a), a = setTimeout((function() {
                            i.highlight(), a = null
                        }), i.options.interval)
                    })), i.highlight(), i
                }
                return d(t, e), i(t, null, [{
                    key: "register",
                    value: function() {
                        o.default.register(f, !0), o.default.register(h, !0)
                    }
                }]), i(t, [{
                    key: "highlight",
                    value: function() {
                        var e = this;
                        if (!this.quill.selection.composing) {
                            this.quill.update(o.default.sources.USER);
                            var t = this.quill.getSelection();
                            this.quill.scroll.descendants(h).forEach((function(t) {
                                t.highlight(e.options.highlight)
                            })), this.quill.update(o.default.sources.SILENT), null != t && this.quill.setSelection(t, o.default.sources.SILENT)
                        }
                    }
                }]), t
            }(s.default);
        p.DEFAULTS = {
            highlight: null == window.hljs ? null : function(e) {
                return window.hljs.highlightAuto(e).value
            },
            interval: 1e3
        }, t.CodeBlock = h, t.CodeToken = f, t.default = p
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <line class=ql-stroke x1=3 x2=15 y1=9 y2=9></line> <line class=ql-stroke x1=3 x2=13 y1=14 y2=14></line> <line class=ql-stroke x1=3 x2=9 y1=4 y2=4></line> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <line class=ql-stroke x1=15 x2=3 y1=9 y2=9></line> <line class=ql-stroke x1=14 x2=4 y1=14 y2=14></line> <line class=ql-stroke x1=12 x2=6 y1=4 y2=4></line> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <line class=ql-stroke x1=15 x2=3 y1=9 y2=9></line> <line class=ql-stroke x1=15 x2=5 y1=14 y2=14></line> <line class=ql-stroke x1=15 x2=9 y1=4 y2=4></line> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <line class=ql-stroke x1=15 x2=3 y1=9 y2=9></line> <line class=ql-stroke x1=15 x2=3 y1=14 y2=14></line> <line class=ql-stroke x1=15 x2=3 y1=4 y2=4></line> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <g class="ql-fill ql-color-label"> <polygon points="6 6.868 6 6 5 6 5 7 5.942 7 6 6.868"></polygon> <rect height=1 width=1 x=4 y=4></rect> <polygon points="6.817 5 6 5 6 6 6.38 6 6.817 5"></polygon> <rect height=1 width=1 x=2 y=6></rect> <rect height=1 width=1 x=3 y=5></rect> <rect height=1 width=1 x=4 y=7></rect> <polygon points="4 11.439 4 11 3 11 3 12 3.755 12 4 11.439"></polygon> <rect height=1 width=1 x=2 y=12></rect> <rect height=1 width=1 x=2 y=9></rect> <rect height=1 width=1 x=2 y=15></rect> <polygon points="4.63 10 4 10 4 11 4.192 11 4.63 10"></polygon> <rect height=1 width=1 x=3 y=8></rect> <path d=M10.832,4.2L11,4.582V4H10.708A1.948,1.948,0,0,1,10.832,4.2Z></path> <path d=M7,4.582L7.168,4.2A1.929,1.929,0,0,1,7.292,4H7V4.582Z></path> <path d=M8,13H7.683l-0.351.8a1.933,1.933,0,0,1-.124.2H8V13Z></path> <rect height=1 width=1 x=12 y=2></rect> <rect height=1 width=1 x=11 y=3></rect> <path d=M9,3H8V3.282A1.985,1.985,0,0,1,9,3Z></path> <rect height=1 width=1 x=2 y=3></rect> <rect height=1 width=1 x=6 y=2></rect> <rect height=1 width=1 x=3 y=2></rect> <rect height=1 width=1 x=5 y=3></rect> <rect height=1 width=1 x=9 y=2></rect> <rect height=1 width=1 x=15 y=14></rect> <polygon points="13.447 10.174 13.469 10.225 13.472 10.232 13.808 11 14 11 14 10 13.37 10 13.447 10.174"></polygon> <rect height=1 width=1 x=13 y=7></rect> <rect height=1 width=1 x=15 y=5></rect> <rect height=1 width=1 x=14 y=6></rect> <rect height=1 width=1 x=15 y=8></rect> <rect height=1 width=1 x=14 y=9></rect> <path d=M3.775,14H3v1H4V14.314A1.97,1.97,0,0,1,3.775,14Z></path> <rect height=1 width=1 x=14 y=3></rect> <polygon points="12 6.868 12 6 11.62 6 12 6.868"></polygon> <rect height=1 width=1 x=15 y=2></rect> <rect height=1 width=1 x=12 y=5></rect> <rect height=1 width=1 x=13 y=4></rect> <polygon points="12.933 9 13 9 13 8 12.495 8 12.933 9"></polygon> <rect height=1 width=1 x=9 y=14></rect> <rect height=1 width=1 x=8 y=15></rect> <path d=M6,14.926V15H7V14.316A1.993,1.993,0,0,1,6,14.926Z></path> <rect height=1 width=1 x=5 y=15></rect> <path d=M10.668,13.8L10.317,13H10v1h0.792A1.947,1.947,0,0,1,10.668,13.8Z></path> <rect height=1 width=1 x=11 y=15></rect> <path d=M14.332,12.2a1.99,1.99,0,0,1,.166.8H15V12H14.245Z></path> <rect height=1 width=1 x=14 y=15></rect> <rect height=1 width=1 x=15 y=11></rect> </g> <polyline class=ql-stroke points="5.5 13 9 5 12.5 13"></polyline> <line class=ql-stroke x1=11.63 x2=6.38 y1=11 y2=11></line> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <rect class="ql-fill ql-stroke" height=3 width=3 x=4 y=5></rect> <rect class="ql-fill ql-stroke" height=3 width=3 x=11 y=5></rect> <path class="ql-even ql-fill ql-stroke" d=M7,8c0,4.031-3,5-3,5></path> <path class="ql-even ql-fill ql-stroke" d=M14,8c0,4.031-3,5-3,5></path> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <path class=ql-stroke d=M5,4H9.5A2.5,2.5,0,0,1,12,6.5v0A2.5,2.5,0,0,1,9.5,9H5A0,0,0,0,1,5,9V4A0,0,0,0,1,5,4Z></path> <path class=ql-stroke d=M5,9h5.5A2.5,2.5,0,0,1,13,11.5v0A2.5,2.5,0,0,1,10.5,14H5a0,0,0,0,1,0,0V9A0,0,0,0,1,5,9Z></path> </svg>'
    }, function(e, t) {
        e.exports = '<svg class="" viewbox="0 0 18 18"> <line class=ql-stroke x1=5 x2=13 y1=3 y2=3></line> <line class=ql-stroke x1=6 x2=9.35 y1=12 y2=3></line> <line class=ql-stroke x1=11 x2=15 y1=11 y2=15></line> <line class=ql-stroke x1=15 x2=11 y1=11 y2=15></line> <rect class=ql-fill height=1 rx=0.5 ry=0.5 width=7 x=2 y=14></rect> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <line class="ql-color-label ql-stroke ql-transparent" x1=3 x2=15 y1=15 y2=15></line> <polyline class=ql-stroke points="5.5 11 9 3 12.5 11"></polyline> <line class=ql-stroke x1=11.63 x2=6.38 y1=9 y2=9></line> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <polygon class="ql-stroke ql-fill" points="3 11 5 9 3 7 3 11"></polygon> <line class="ql-stroke ql-fill" x1=15 x2=11 y1=4 y2=4></line> <path class=ql-fill d=M11,3a3,3,0,0,0,0,6h1V3H11Z></path> <rect class=ql-fill height=11 width=1 x=11 y=4></rect> <rect class=ql-fill height=11 width=1 x=13 y=4></rect> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <polygon class="ql-stroke ql-fill" points="15 12 13 10 15 8 15 12"></polygon> <line class="ql-stroke ql-fill" x1=9 x2=5 y1=4 y2=4></line> <path class=ql-fill d=M5,3A3,3,0,0,0,5,9H6V3H5Z></path> <rect class=ql-fill height=11 width=1 x=5 y=4></rect> <rect class=ql-fill height=11 width=1 x=7 y=4></rect> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <path class=ql-fill d=M14,16H4a1,1,0,0,1,0-2H14A1,1,0,0,1,14,16Z /> <path class=ql-fill d=M14,4H4A1,1,0,0,1,4,2H14A1,1,0,0,1,14,4Z /> <rect class=ql-fill x=3 y=6 width=12 height=6 rx=1 ry=1 /> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <path class=ql-fill d=M13,16H5a1,1,0,0,1,0-2h8A1,1,0,0,1,13,16Z /> <path class=ql-fill d=M13,4H5A1,1,0,0,1,5,2h8A1,1,0,0,1,13,4Z /> <rect class=ql-fill x=2 y=6 width=14 height=6 rx=1 ry=1 /> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <path class=ql-fill d=M15,8H13a1,1,0,0,1,0-2h2A1,1,0,0,1,15,8Z /> <path class=ql-fill d=M15,12H13a1,1,0,0,1,0-2h2A1,1,0,0,1,15,12Z /> <path class=ql-fill d=M15,16H5a1,1,0,0,1,0-2H15A1,1,0,0,1,15,16Z /> <path class=ql-fill d=M15,4H5A1,1,0,0,1,5,2H15A1,1,0,0,1,15,4Z /> <rect class=ql-fill x=2 y=6 width=8 height=6 rx=1 ry=1 /> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <path class=ql-fill d=M5,8H3A1,1,0,0,1,3,6H5A1,1,0,0,1,5,8Z /> <path class=ql-fill d=M5,12H3a1,1,0,0,1,0-2H5A1,1,0,0,1,5,12Z /> <path class=ql-fill d=M13,16H3a1,1,0,0,1,0-2H13A1,1,0,0,1,13,16Z /> <path class=ql-fill d=M13,4H3A1,1,0,0,1,3,2H13A1,1,0,0,1,13,4Z /> <rect class=ql-fill x=8 y=6 width=8 height=6 rx=1 ry=1 transform="translate(24 18) rotate(-180)"/> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <path class=ql-fill d=M11.759,2.482a2.561,2.561,0,0,0-3.53.607A7.656,7.656,0,0,0,6.8,6.2C6.109,9.188,5.275,14.677,4.15,14.927a1.545,1.545,0,0,0-1.3-.933A0.922,0.922,0,0,0,2,15.036S1.954,16,4.119,16s3.091-2.691,3.7-5.553c0.177-.826.36-1.726,0.554-2.6L8.775,6.2c0.381-1.421.807-2.521,1.306-2.676a1.014,1.014,0,0,0,1.02.56A0.966,0.966,0,0,0,11.759,2.482Z></path> <rect class=ql-fill height=1.6 rx=0.8 ry=0.8 width=5 x=5.15 y=6.2></rect> <path class=ql-fill d=M13.663,12.027a1.662,1.662,0,0,1,.266-0.276q0.193,0.069.456,0.138a2.1,2.1,0,0,0,.535.069,1.075,1.075,0,0,0,.767-0.3,1.044,1.044,0,0,0,.314-0.8,0.84,0.84,0,0,0-.238-0.619,0.8,0.8,0,0,0-.594-0.239,1.154,1.154,0,0,0-.781.3,4.607,4.607,0,0,0-.781,1q-0.091.15-.218,0.346l-0.246.38c-0.068-.288-0.137-0.582-0.212-0.885-0.459-1.847-2.494-.984-2.941-0.8-0.482.2-.353,0.647-0.094,0.529a0.869,0.869,0,0,1,1.281.585c0.217,0.751.377,1.436,0.527,2.038a5.688,5.688,0,0,1-.362.467,2.69,2.69,0,0,1-.264.271q-0.221-.08-0.471-0.147a2.029,2.029,0,0,0-.522-0.066,1.079,1.079,0,0,0-.768.3A1.058,1.058,0,0,0,9,15.131a0.82,0.82,0,0,0,.832.852,1.134,1.134,0,0,0,.787-0.3,5.11,5.11,0,0,0,.776-0.993q0.141-.219.215-0.34c0.046-.076.122-0.194,0.223-0.346a2.786,2.786,0,0,0,.918,1.726,2.582,2.582,0,0,0,2.376-.185c0.317-.181.212-0.565,0-0.494A0.807,0.807,0,0,1,14.176,15a5.159,5.159,0,0,1-.913-2.446l0,0Q13.487,12.24,13.663,12.027Z></path> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewBox="0 0 18 18"> <path class=ql-fill d=M10,4V14a1,1,0,0,1-2,0V10H3v4a1,1,0,0,1-2,0V4A1,1,0,0,1,3,4V8H8V4a1,1,0,0,1,2,0Zm6.06787,9.209H14.98975V7.59863a.54085.54085,0,0,0-.605-.60547h-.62744a1.01119,1.01119,0,0,0-.748.29688L11.645,8.56641a.5435.5435,0,0,0-.022.8584l.28613.30762a.53861.53861,0,0,0,.84717.0332l.09912-.08789a1.2137,1.2137,0,0,0,.2417-.35254h.02246s-.01123.30859-.01123.60547V13.209H12.041a.54085.54085,0,0,0-.605.60547v.43945a.54085.54085,0,0,0,.605.60547h4.02686a.54085.54085,0,0,0,.605-.60547v-.43945A.54085.54085,0,0,0,16.06787,13.209Z /> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewBox="0 0 18 18"> <path class=ql-fill d=M16.73975,13.81445v.43945a.54085.54085,0,0,1-.605.60547H11.855a.58392.58392,0,0,1-.64893-.60547V14.0127c0-2.90527,3.39941-3.42187,3.39941-4.55469a.77675.77675,0,0,0-.84717-.78125,1.17684,1.17684,0,0,0-.83594.38477c-.2749.26367-.561.374-.85791.13184l-.4292-.34082c-.30811-.24219-.38525-.51758-.1543-.81445a2.97155,2.97155,0,0,1,2.45361-1.17676,2.45393,2.45393,0,0,1,2.68408,2.40918c0,2.45312-3.1792,2.92676-3.27832,3.93848h2.79443A.54085.54085,0,0,1,16.73975,13.81445ZM9,3A.99974.99974,0,0,0,8,4V8H3V4A1,1,0,0,0,1,4V14a1,1,0,0,0,2,0V10H8v4a1,1,0,0,0,2,0V4A.99974.99974,0,0,0,9,3Z /> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <line class=ql-stroke x1=7 x2=13 y1=4 y2=4></line> <line class=ql-stroke x1=5 x2=11 y1=14 y2=14></line> <line class=ql-stroke x1=8 x2=10 y1=14 y2=4></line> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <rect class=ql-stroke height=10 width=12 x=3 y=4></rect> <circle class=ql-fill cx=6 cy=7 r=1></circle> <polyline class="ql-even ql-fill" points="5 12 5 11 7 9 8 10 11 7 13 9 13 12 5 12"></polyline> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <line class=ql-stroke x1=3 x2=15 y1=14 y2=14></line> <line class=ql-stroke x1=3 x2=15 y1=4 y2=4></line> <line class=ql-stroke x1=9 x2=15 y1=9 y2=9></line> <polyline class="ql-fill ql-stroke" points="3 7 3 11 5 9 3 7"></polyline> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <line class=ql-stroke x1=3 x2=15 y1=14 y2=14></line> <line class=ql-stroke x1=3 x2=15 y1=4 y2=4></line> <line class=ql-stroke x1=9 x2=15 y1=9 y2=9></line> <polyline class=ql-stroke points="5 7 5 11 3 9 5 7"></polyline> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <line class=ql-stroke x1=7 x2=11 y1=7 y2=11></line> <path class="ql-even ql-stroke" d=M8.9,4.577a3.476,3.476,0,0,1,.36,4.679A3.476,3.476,0,0,1,4.577,8.9C3.185,7.5,2.035,6.4,4.217,4.217S7.5,3.185,8.9,4.577Z></path> <path class="ql-even ql-stroke" d=M13.423,9.1a3.476,3.476,0,0,0-4.679-.36,3.476,3.476,0,0,0,.36,4.679c1.392,1.392,2.5,2.542,4.679.36S14.815,10.5,13.423,9.1Z></path> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <line class=ql-stroke x1=7 x2=15 y1=4 y2=4></line> <line class=ql-stroke x1=7 x2=15 y1=9 y2=9></line> <line class=ql-stroke x1=7 x2=15 y1=14 y2=14></line> <line class="ql-stroke ql-thin" x1=2.5 x2=4.5 y1=5.5 y2=5.5></line> <path class=ql-fill d=M3.5,6A0.5,0.5,0,0,1,3,5.5V3.085l-0.276.138A0.5,0.5,0,0,1,2.053,3c-0.124-.247-0.023-0.324.224-0.447l1-.5A0.5,0.5,0,0,1,4,2.5v3A0.5,0.5,0,0,1,3.5,6Z></path> <path class="ql-stroke ql-thin" d=M4.5,10.5h-2c0-.234,1.85-1.076,1.85-2.234A0.959,0.959,0,0,0,2.5,8.156></path> <path class="ql-stroke ql-thin" d=M2.5,14.846a0.959,0.959,0,0,0,1.85-.109A0.7,0.7,0,0,0,3.75,14a0.688,0.688,0,0,0,.6-0.736,0.959,0.959,0,0,0-1.85-.109></path> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <line class=ql-stroke x1=6 x2=15 y1=4 y2=4></line> <line class=ql-stroke x1=6 x2=15 y1=9 y2=9></line> <line class=ql-stroke x1=6 x2=15 y1=14 y2=14></line> <line class=ql-stroke x1=3 x2=3 y1=4 y2=4></line> <line class=ql-stroke x1=3 x2=3 y1=9 y2=9></line> <line class=ql-stroke x1=3 x2=3 y1=14 y2=14></line> </svg>'
    }, function(e, t) {
        e.exports = '<svg class="" viewbox="0 0 18 18"> <line class=ql-stroke x1=9 x2=15 y1=4 y2=4></line> <polyline class=ql-stroke points="3 4 4 5 6 3"></polyline> <line class=ql-stroke x1=9 x2=15 y1=14 y2=14></line> <polyline class=ql-stroke points="3 14 4 15 6 13"></polyline> <line class=ql-stroke x1=9 x2=15 y1=9 y2=9></line> <polyline class=ql-stroke points="3 9 4 10 6 8"></polyline> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <path class=ql-fill d=M15.5,15H13.861a3.858,3.858,0,0,0,1.914-2.975,1.8,1.8,0,0,0-1.6-1.751A1.921,1.921,0,0,0,12.021,11.7a0.50013,0.50013,0,1,0,.957.291h0a0.914,0.914,0,0,1,1.053-.725,0.81,0.81,0,0,1,.744.762c0,1.076-1.16971,1.86982-1.93971,2.43082A1.45639,1.45639,0,0,0,12,15.5a0.5,0.5,0,0,0,.5.5h3A0.5,0.5,0,0,0,15.5,15Z /> <path class=ql-fill d=M9.65,5.241a1,1,0,0,0-1.409.108L6,7.964,3.759,5.349A1,1,0,0,0,2.192,6.59178Q2.21541,6.6213,2.241,6.649L4.684,9.5,2.241,12.35A1,1,0,0,0,3.71,13.70722q0.02557-.02768.049-0.05722L6,11.036,8.241,13.65a1,1,0,1,0,1.567-1.24277Q9.78459,12.3777,9.759,12.35L7.316,9.5,9.759,6.651A1,1,0,0,0,9.65,5.241Z /> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <path class=ql-fill d=M15.5,7H13.861a4.015,4.015,0,0,0,1.914-2.975,1.8,1.8,0,0,0-1.6-1.751A1.922,1.922,0,0,0,12.021,3.7a0.5,0.5,0,1,0,.957.291,0.917,0.917,0,0,1,1.053-.725,0.81,0.81,0,0,1,.744.762c0,1.077-1.164,1.925-1.934,2.486A1.423,1.423,0,0,0,12,7.5a0.5,0.5,0,0,0,.5.5h3A0.5,0.5,0,0,0,15.5,7Z /> <path class=ql-fill d=M9.651,5.241a1,1,0,0,0-1.41.108L6,7.964,3.759,5.349a1,1,0,1,0-1.519,1.3L4.683,9.5,2.241,12.35a1,1,0,1,0,1.519,1.3L6,11.036,8.241,13.65a1,1,0,0,0,1.519-1.3L7.317,9.5,9.759,6.651A1,1,0,0,0,9.651,5.241Z /> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <line class="ql-stroke ql-thin" x1=15.5 x2=2.5 y1=8.5 y2=9.5></line> <path class=ql-fill d=M9.007,8C6.542,7.791,6,7.519,6,6.5,6,5.792,7.283,5,9,5c1.571,0,2.765.679,2.969,1.309a1,1,0,0,0,1.9-.617C13.356,4.106,11.354,3,9,3,6.2,3,4,4.538,4,6.5a3.2,3.2,0,0,0,.5,1.843Z></path> <path class=ql-fill d=M8.984,10C11.457,10.208,12,10.479,12,11.5c0,0.708-1.283,1.5-3,1.5-1.571,0-2.765-.679-2.969-1.309a1,1,0,1,0-1.9.617C4.644,13.894,6.646,15,9,15c2.8,0,5-1.538,5-3.5a3.2,3.2,0,0,0-.5-1.843Z></path> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <path class=ql-stroke d=M5,3V9a4.012,4.012,0,0,0,4,4H9a4.012,4.012,0,0,0,4-4V3></path> <rect class=ql-fill height=1 rx=0.5 ry=0.5 width=12 x=3 y=15></rect> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <rect class=ql-stroke height=12 width=12 x=3 y=3></rect> <rect class=ql-fill height=12 width=1 x=5 y=3></rect> <rect class=ql-fill height=12 width=1 x=12 y=3></rect> <rect class=ql-fill height=2 width=8 x=5 y=8></rect> <rect class=ql-fill height=1 width=3 x=3 y=5></rect> <rect class=ql-fill height=1 width=3 x=3 y=7></rect> <rect class=ql-fill height=1 width=3 x=3 y=10></rect> <rect class=ql-fill height=1 width=3 x=3 y=12></rect> <rect class=ql-fill height=1 width=3 x=12 y=5></rect> <rect class=ql-fill height=1 width=3 x=12 y=7></rect> <rect class=ql-fill height=1 width=3 x=12 y=10></rect> <rect class=ql-fill height=1 width=3 x=12 y=12></rect> </svg>'
    }, function(e, t) {
        e.exports = '<svg viewbox="0 0 18 18"> <polygon class=ql-stroke points="7 11 9 13 11 11 7 11"></polygon> <polygon class=ql-stroke points="7 7 9 5 11 7 7 7"></polygon> </svg>'
    }, function(e, t, n) {
        "use strict";
        Object.defineProperty(t, "__esModule", {
            value: !0
        }), t.default = t.BubbleTooltip = void 0;
        var i = function e(t, n, i) {
                null === t && (t = Function.prototype);
                var a = Object.getOwnPropertyDescriptor(t, n);
                if (void 0 === a) {
                    var r = Object.getPrototypeOf(t);
                    return null === r ? void 0 : e(r, n, i)
                }
                if ("value" in a) return a.value;
                var o = a.get;
                return void 0 !== o ? o.call(i) : void 0
            },
            a = function() {
                function e(e, t) {
                    for (var n = 0; n < t.length; n++) {
                        var i = t[n];
                        i.enumerable = i.enumerable || !1, i.configurable = !0, "value" in i && (i.writable = !0), Object.defineProperty(e, i.key, i)
                    }
                }
                return function(t, n, i) {
                    return n && e(t.prototype, n), i && e(t, i), t
                }
            }(),
            r = d(n(3)),
            o = d(n(8)),
            s = n(43),
            l = d(s),
            u = n(15),
            c = d(n(41));

        function d(e) {
            return e && e.__esModule ? e : {
                default: e
            }
        }

        function h(e, t) {
            if (!(e instanceof t)) throw new TypeError("Cannot call a class as a function")
        }

        function f(e, t) {
            if (!e) throw new ReferenceError("this hasn't been initialised - super() hasn't been called");
            return !t || "object" != typeof t && "function" != typeof t ? e : t
        }

        function p(e, t) {
            if ("function" != typeof t && null !== t) throw new TypeError("Super expression must either be null or a function, not " + typeof t);
            e.prototype = Object.create(t && t.prototype, {
                constructor: {
                    value: e,
                    enumerable: !1,
                    writable: !0,
                    configurable: !0
                }
            }), t && (Object.setPrototypeOf ? Object.setPrototypeOf(e, t) : e.__proto__ = t)
        }
        var m = [
                ["bold", "italic", "link"],
                [{
                    header: 1
                }, {
                    header: 2
                }, "blockquote"]
            ],
            g = function(e) {
                function t(e, n) {
                    h(this, t), null != n.modules.toolbar && null == n.modules.toolbar.container && (n.modules.toolbar.container = m);
                    var i = f(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this, e, n));
                    return i.quill.container.classList.add("ql-bubble"), i
                }
                return p(t, e), a(t, [{
                    key: "extendToolbar",
                    value: function(e) {
                        this.tooltip = new v(this.quill, this.options.bounds), this.tooltip.root.appendChild(e.container), this.buildButtons([].slice.call(e.container.querySelectorAll("button")), c.default), this.buildPickers([].slice.call(e.container.querySelectorAll("select")), c.default)
                    }
                }]), t
            }(l.default);
        g.DEFAULTS = (0, r.default)(!0, {}, l.default.DEFAULTS, {
            modules: {
                toolbar: {
                    handlers: {
                        link: function(e) {
                            e ? this.quill.theme.tooltip.edit() : this.quill.format("link", !1)
                        }
                    }
                }
            }
        });
        var v = function(e) {
            function t(e, n) {
                h(this, t);
                var i = f(this, (t.__proto__ || Object.getPrototypeOf(t)).call(this, e, n));
                return i.quill.on(o.default.events.EDITOR_CHANGE, (function(e, t, n, a) {
                    if (e === o.default.events.SELECTION_CHANGE)
                        if (null != t && t.length > 0 && a === o.default.sources.USER) {
                            i.show(), i.root.style.left = "0px", i.root.style.width = "", i.root.style.width = i.root.offsetWidth + "px";
                            var r = i.quill.getLines(t.index, t.length);
                            if (1 === r.length) i.position(i.quill.getBounds(t));
                            else {
                                var s = r[r.length - 1],
                                    l = i.quill.getIndex(s),
                                    c = Math.min(s.length() - 1, t.index + t.length - l),
                                    d = i.quill.getBounds(new u.Range(l, c));
                                i.position(d)
                            }
                        } else document.activeElement !== i.textbox && i.quill.hasFocus() && i.hide()
                })), i
            }
            return p(t, e), a(t, [{
                key: "listen",
                value: function() {
                    var e = this;
                    i(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "listen", this).call(this), this.root.querySelector(".ql-close").addEventListener("click", (function() {
                        e.root.classList.remove("ql-editing")
                    })), this.quill.on(o.default.events.SCROLL_OPTIMIZE, (function() {
                        setTimeout((function() {
                            if (!e.root.classList.contains("ql-hidden")) {
                                var t = e.quill.getSelection();
                                null != t && e.position(e.quill.getBounds(t))
                            }
                        }), 1)
                    }))
                }
            }, {
                key: "cancel",
                value: function() {
                    this.show()
                }
            }, {
                key: "position",
                value: function(e) {
                    var n = i(t.prototype.__proto__ || Object.getPrototypeOf(t.prototype), "position", this).call(this, e),
                        a = this.root.querySelector(".ql-tooltip-arrow");
                    if (a.style.marginLeft = "", 0 === n) return n;
                    a.style.marginLeft = -1 * n - a.offsetWidth / 2 + "px"
                }
            }]), t
        }(s.BaseTooltip);
        v.TEMPLATE = ['<span class="ql-tooltip-arrow"></span>', '<div class="ql-tooltip-editor">', '<input type="text" data-formula="e=mc^2" data-link="https://quilljs.com" data-video="Embed URL">', '<a class="ql-close"></a>', "</div>"].join(""), t.BubbleTooltip = v, t.default = g
    }, function(e, t, n) {
        e.exports = n(63)
    }]).default
})),
function(e) {
    "function" == typeof define && define.amd ? define(e) : e()
}((function() {
            "use strict";

            function e(e, t) {
                t = t || {
                    bubbles: !1,
                    cancelable: !1,
                    detail: void 0
                };
                var n = document.createEvent("CustomEvent");
                return n.initCustomEvent(e, t.bubbles, t.cancelable, t.detail), n
            }

            function t(e) {
                return (t = "function" == typeof Symbol && "symbol" == typeof Symbol.iterator ? function(e) {
                    return typeof e
                } : function(e) {
                    return e && "function" == typeof Symbol && e.constructor === Symbol && e !== Symbol.prototype ? "symbol" : typeof e
                })(e)
            }
            var n;
            "".trim || (String.prototype.trim = function() {
                return this.replace(/^[\sÃ¯Â»Â¿]+|[\sÃ¯Â»Â¿]+$/g, "")
            }), window.NodeList && !NodeList.prototype.forEach && (NodeList.prototype.forEach = Array.prototype.forEach), Array.prototype.findIndex || Object.defineProperty(Array.prototype, "findIndex", {
                value: function(e) {
                    if (null == this) throw new TypeError('"this" is null or not defined');
                    var t = Object(this),
                        n = t.length >>> 0;
                    if ("function" != typeof e) throw new TypeError("predicate must be a function");
                    for (var i = arguments[1], a = 0; a < n;) {
                        var r = t[a];
                        if (e.call(i, r, a, t)) return a;
                        a++
                    }
                    return -1
                },
                configurable: !0,
                writable: !0
            }), Array.prototype.includes || (Array.prototype.includes = function(e) {
                return !!~this.indexOf(e)
            }), Array.prototype.some || (Array.prototype.some = function(e, t) {
                if (null == this) throw new TypeError("Array.prototype.some called on null or undefined");
                if ("function" != typeof e) throw new TypeError;
                for (var n = Object(this), i = n.length >>> 0, a = 0; a < i; a++)
                    if (a in n && e.call(t, n[a], a, n)) return !0;
                return !1
            }), String.prototype.includes || (String.prototype.includes = function(e, t) {
                return "number" != typeof t && (t = 0), !(t + e.length > this.length) && -1 !== this.indexOf(e, t)
            }), "function" != typeof Object.assign && Object.defineProperty(Object, "assign", {
                value: function(e, t) {
                    if (null == e) throw new TypeError("Cannot convert undefined or null to object");
                    for (var n = Object(e), i = 1; i < arguments.length; i++) {
                        var a = arguments[i];
                        if (null != a)
                            for (var r in a) Object.prototype.hasOwnProperty.call(a, r) && (n[r] = a[r])
                    }
                    return n
                },
                writable: !0,
                configurable: !0
            }), e.prototype = window.Event.prototype, "function" != typeof window.CustomEvent && (window.CustomEvent = e), Element.prototype.matches || (Element.prototype.matches = Element.prototype.msMatchesSelector || Element.prototype.webkitMatchesSelector), Element.prototype.closest || (Element.prototype.closest = function(e) {
                var t = this;
                if (!document.documentElement.contains(t)) return null;
                do {
                    if (t.matches(e)) return t;
                    t = t.parentElement || t.parentNode
                } while (null !== t && 1 === t.nodeType);
                return null
            }), document.execCommand("AutoUrlDetect", !1, !1),