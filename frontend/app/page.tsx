"use client";

import { useEffect, useState, useCallback } from "react";

type LimitStatus = "On Track" | "Warning" | "Exceeded";
type Period = "monthly" | "weekly";
type Category =
  | "Food & Dining" | "Transport" | "Entertainment"
  | "Shopping" | "Utilities" | "Health" | "Other";

interface ActivityDto {
  id: number;
  category: string;
  description: string;
  amount: number;
  date: string;
}

interface LimitSummaryDto {
  limitId: number;
  category: Category;
  limitAmount: number;
  period: Period;
  totalUsage: number;
  usagePercent: number;
  status: LimitStatus;
  activities: ActivityDto[];
}

const CATEGORIES: Category[] = [
  "Food & Dining", "Transport", "Entertainment",
  "Shopping", "Utilities", "Health", "Other",
];

const fmt = (n: number) =>
  new Intl.NumberFormat("en-NG", { style: "currency", currency: "NGN", maximumFractionDigits: 0 }).format(n);

const STATUS_CONFIG: Record<LimitStatus, { color: string; icon: string }> = {
  "On Track": { color: "#10b981", icon: "✓" },
  Warning: { color: "#f59e0b", icon: "!" },
  Exceeded: { color: "#ef4444", icon: "✕" },
};

const CATEGORY_ICONS: Record<Category, string> = {
  "Food & Dining": "🍽️",
  "Transport": "🚗",
  "Entertainment": "🎬",
  "Shopping": "🛍️",
  "Utilities": "💡",
  "Health": "💊",
  "Other": "📦",
};

function CategoryLimitRow({ s }: { s: LimitSummaryDto }) {
  const config = STATUS_CONFIG[s.status];
  const remaining = Math.max(0, s.limitAmount - s.totalUsage);

  return (
    <div className="rounded-lg border border-gray-700 p-6 mb-4 bg-gray-900/50 hover:bg-gray-900/70 transition-colors">
      <div className="flex items-start justify-between mb-4">
        <div className="flex items-start gap-4">
          <div className="text-2xl">{CATEGORY_ICONS[s.category]}</div>
          <div>
            <h3 className="text-base font-bold text-white">{s.category}</h3>
            <p className="text-xs text-gray-500 uppercase">{s.period}</p>
          </div>
        </div>
        <div className="text-right">
          <p className="text-lg font-bold text-white">{fmt(s.totalUsage)} / {fmt(s.limitAmount)}</p>
          <div className="flex items-center justify-end gap-2 mt-1">
            <div
              className="w-4 h-4 rounded-full flex items-center justify-center text-xs font-bold text-white"
              style={{ backgroundColor: config.color }}
            >
              {config.icon}
            </div>
            <span className="text-xs font-semibold" style={{ color: config.color }}>
              {s.status}
            </span>
          </div>
        </div>
      </div>

      {/* Progress Bar */}
      <div className="mb-3">
        <div className="flex justify-between mb-2">
          <span className="text-xs text-gray-400">{s.usagePercent}%</span>
        </div>
        <div className="w-full h-2 bg-gray-700 rounded-full overflow-hidden">
          <div
            className="h-full transition-all"
            style={{
              backgroundColor: config.color,
              width: `${Math.min(s.usagePercent, 100)}%`,
            }}
          />
        </div>
      </div>

      {/* Recent Activities */}
      {s.activities.length > 0 && (
        <div className="mt-4 pt-4 border-t border-gray-700">
          <p className="text-xs text-gray-500 font-semibold mb-2">Recent Activities</p>
          <div className="space-y-1.5">
            {s.activities.slice(0, 2).map((a) => (
              <div key={a.id} className="flex justify-between items-center text-xs">
                <span className="text-gray-400">{a.description}</span>
                <span className="text-white font-semibold">{fmt(a.amount)}</span>
              </div>
            ))}
          </div>
        </div>
      )}
    </div>
  );
}

function CreateLimitModal({
  onClose,
  onSaved,
  existing,
}: {
  onClose: () => void;
  onSaved: () => void;
  existing: Category[];
}) {
  const [category, setCategory] = useState<Category | "">("");
  const [amount, setAmount] = useState("");
  const [period, setPeriod] = useState<Period>("monthly");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const available = CATEGORIES.filter((c) => !existing.includes(c));

  async function submit() {
    setError("");
    if (!category) return setError("Select category");
    const parsed = parseFloat(amount);
    if (!parsed || parsed <= 0) return setError("Invalid amount");
    setLoading(true);
    try {
      const res = await fetch("/api/limits", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ category, limitAmount: parsed, period }),
      });
      const json = await res.json();
      if (!res.ok) throw new Error(json.error || "Failed");
      onSaved();
      onClose();
    } catch (e: unknown) {
      setError(e instanceof Error ? e.message : "Error");
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/50 backdrop-blur-sm">
      <div className="w-full max-w-md bg-gray-900 rounded-xl shadow-xl p-6 border border-gray-700">
        <h2 className="text-lg font-bold text-white mb-5">Create New Limit</h2>

        {available.length === 0 ? (
          <p className="text-sm text-gray-400">All categories have limits</p>
        ) : (
          <>
            <div className="space-y-4 mb-5">
              <div>
                <label className="block text-xs font-semibold text-gray-300 mb-2">Category</label>
                <select
                  value={category}
                  onChange={(e) => setCategory(e.target.value as Category)}
                  className="w-full px-4 py-2.5 border border-gray-700 rounded-lg bg-gray-800 text-white text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                >
                  <option value="">Select category...</option>
                  {available.map((c) => (
                    <option key={c} value={c}>{c}</option>
                  ))}
                </select>
              </div>

              <div>
                <label className="block text-xs font-semibold text-gray-300 mb-2">Amount (₦)</label>
                <input
                  type="number"
                  value={amount}
                  onChange={(e) => setAmount(e.target.value)}
                  placeholder="50000"
                  className="w-full px-4 py-2.5 border border-gray-700 rounded-lg bg-gray-800 text-white text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
                />
              </div>

              <div>
                <label className="block text-xs font-semibold text-gray-300 mb-2">Period</label>
                <div className="flex gap-3">
                  {(["monthly", "weekly"] as Period[]).map((p) => (
                    <button
                      key={p}
                      onClick={() => setPeriod(p)}
                      className={`flex-1 py-2.5 rounded-lg text-xs font-semibold transition-all ${
                        period === p
                          ? "bg-blue-600 text-white"
                          : "bg-gray-800 text-gray-300 hover:bg-gray-700"
                      }`}
                    >
                      {p === "monthly" ? "Monthly" : "Weekly"}
                    </button>
                  ))}
                </div>
              </div>
            </div>

            {error && <p className="text-xs text-red-500 mb-5 p-3 bg-red-900/30 rounded-lg">{error}</p>}

            <button
              onClick={submit}
              disabled={loading}
              className="w-full py-2.5 bg-blue-600 text-white font-semibold text-sm rounded-lg hover:bg-blue-700 transition-colors disabled:opacity-50"
            >
              {loading ? "Creating..." : "Create Limit"}
            </button>
          </>
        )}
      </div>
    </div>
  );
}

export default function Home() {
  const [summaries, setSummaries] = useState<LimitSummaryDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);

  const load = useCallback(async () => {
    setLoading(true);
    try {
      const res = await fetch("/api/limit-summary");
      setSummaries(await res.json());
    } catch (e) {
      console.error("Error:", e);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    load();
  }, [load]);

  const totalSpent = summaries.reduce((sum, s) => sum + s.totalUsage, 0);
  const totalLimit = summaries.reduce((sum, s) => sum + s.limitAmount, 0);
  const remaining = totalLimit - totalSpent;

  const onTrack = summaries.filter((s) => s.status === "On Track").length;
  const warning = summaries.filter((s) => s.status === "Warning").length;
  const exceeded = summaries.filter((s) => s.status === "Exceeded").length;

  return (
    <div className="min-h-screen bg-gray-950 text-white flex">
      {/* Sidebar */}
      <div className="w-64 bg-gray-900 border-r border-gray-800 p-6 flex flex-col">
        <div className="flex items-center gap-3 mb-10">
          <div className="w-8 h-8 bg-blue-600 rounded-lg flex items-center justify-center font-bold">✓</div>
          <h1 className="text-lg font-bold">SpendGuard</h1>
        </div>

        <nav className="space-y-2 flex-1">
          {[
            { icon: "🏠", label: "Dashboard" },
            { icon: "📊", label: "Limits" },
            { icon: "📈", label: "Activities" },
            { icon: "📋", label: "Summary" },
            { icon: "📉", label: "Reports" },
            { icon: "⚙️", label: "Settings" },
          ].map((item) => (
            <button
              key={item.label}
              className={`w-full flex items-center gap-3 px-4 py-3 rounded-lg text-sm font-medium transition-colors ${
                item.label === "Dashboard"
                  ? "bg-gray-800 text-white"
                  : "text-gray-400 hover:text-white hover:bg-gray-800/50"
              }`}
            >
              <span>{item.icon}</span>
              {item.label}
            </button>
          ))}
        </nav>

        {/* Total Overview */}
        <div className="border-t border-gray-800 pt-6">
          <p className="text-xs text-gray-500 font-semibold mb-4 uppercase">Total Overview</p>
          <div className="space-y-3 text-sm">
            <div>
              <p className="text-gray-500 text-xs">Total Limit</p>
              <p className="text-lg font-bold">{fmt(totalLimit)}</p>
            </div>
            <div>
              <p className="text-gray-500 text-xs">Total Spent</p>
              <p className="text-lg font-bold">{fmt(totalSpent)}</p>
            </div>
            <div>
              <p className="text-gray-500 text-xs">Remaining</p>
              <p className="text-lg font-bold" style={{ color: remaining > 0 ? "#10b981" : "#ef4444" }}>
                {fmt(remaining)}
              </p>
              <p className="text-xs text-gray-500 mt-1">
                {totalLimit > 0 ? ((remaining / totalLimit) * 100).toFixed(1) : 0}% remaining
              </p>
            </div>
          </div>
        </div>
      </div>

      {/* Main Content */}
      <div className="flex-1 p-8">
        {/* Header */}
        <div className="flex justify-between items-center mb-8">
          <div>
            <h2 className="text-3xl font-bold text-white mb-2">Good morning, Isaac 👋</h2>
            <p className="text-gray-400">Here's how you're tracking against your limits.</p>
          </div>
          <button
            onClick={() => setShowModal(true)}
            className="px-6 py-2.5 bg-blue-600 text-white font-semibold rounded-lg hover:bg-blue-700 transition-colors"
          >
            + Create Limit
          </button>
        </div>

        {!loading && summaries.length > 0 && (
          <>
            {/* Stat Cards */}
            <div className="grid grid-cols-4 gap-4 mb-10">
              <div className="rounded-lg border border-gray-700 bg-gray-900/50 p-5">
                <div className="flex items-center gap-3 mb-3">
                  <div className="w-10 h-10 rounded-full flex items-center justify-center" style={{ backgroundColor: "#10b98115" }}>
                    <span style={{ color: "#10b981" }}>✓</span>
                  </div>
                  <div>
                    <p className="text-gray-500 text-xs font-semibold">On Track</p>
                    <p className="text-2xl font-bold text-white">{onTrack}</p>
                  </div>
                </div>
                <p className="text-xs text-gray-400">60% of limits</p>
              </div>

              <div className="rounded-lg border border-gray-700 bg-gray-900/50 p-5">
                <div className="flex items-center gap-3 mb-3">
                  <div className="w-10 h-10 rounded-full flex items-center justify-center" style={{ backgroundColor: "#f59e0b15" }}>
                    <span style={{ color: "#f59e0b" }}>!</span>
                  </div>
                  <div>
                    <p className="text-gray-500 text-xs font-semibold">Warning</p>
                    <p className="text-2xl font-bold text-white">{warning}</p>
                  </div>
                </div>
                <p className="text-xs text-gray-400">15% of limits</p>
              </div>

              <div className="rounded-lg border border-gray-700 bg-gray-900/50 p-5">
                <div className="flex items-center gap-3 mb-3">
                  <div className="w-10 h-10 rounded-full flex items-center justify-center" style={{ backgroundColor: "#ef444415" }}>
                    <span style={{ color: "#ef4444" }}>✕</span>
                  </div>
                  <div>
                    <p className="text-gray-500 text-xs font-semibold">Exceeded</p>
                    <p className="text-2xl font-bold text-white">{exceeded}</p>
                  </div>
                </div>
                <p className="text-xs text-gray-400">5% of limits</p>
              </div>

              <div className="rounded-lg border border-gray-700 bg-gray-900/50 p-5">
                <div className="flex items-center gap-3 mb-3">
                  <div className="w-10 h-10 rounded-full flex items-center justify-center" style={{ backgroundColor: "#3b82f615" }}>
                    <span style={{ color: "#3b82f6" }}>📊</span>
                  </div>
                  <div>
                    <p className="text-gray-500 text-xs font-semibold">Total Limits</p>
                    <p className="text-2xl font-bold text-white">{summaries.length}</p>
                  </div>
                </div>
                <p className="text-xs text-gray-400">Across all categories</p>
              </div>
            </div>

            {/* Category Limits */}
            <div>
              <h3 className="text-xl font-bold text-white mb-4">Category Limits</h3>
              <div className="grid grid-cols-2 gap-4">
                {summaries.map((s) => (
                  <CategoryLimitRow key={s.limitId} s={s} />
                ))}
              </div>
            </div>
          </>
        )}

        {!loading && summaries.length === 0 && (
          <div className="text-center py-20">
            <p className="text-4xl mb-4">📊</p>
            <p className="text-2xl font-bold text-white mb-2">No limits yet</p>
            <p className="text-gray-400 mb-8">Create your first budget limit to get started</p>
            <button
              onClick={() => setShowModal(true)}
              className="px-6 py-3 bg-blue-600 text-white font-semibold rounded-lg hover:bg-blue-700"
            >
              Create First Limit
            </button>
          </div>
        )}
      </div>

      {showModal && (
        <CreateLimitModal
          onClose={() => setShowModal(false)}
          onSaved={load}
          existing={summaries.map((s) => s.category)}
        />
      )}
    </div>
  );
}
