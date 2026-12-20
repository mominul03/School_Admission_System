import { useEffect, useState } from 'react';
import { createRoot } from 'react-dom/client';
import './style.css';

interface SchoolClass {
  id: string;
  name: string;
  totalSeats: number;
  heldSeats: number;
  confirmedSeats: number;
  availableSeats: number;
}

interface Hold {
  holdId: string;
  classId: string;
  studentId: string;
  status: string;
  expiresAt: string;
}

async function api<T>(
  path: string,
  method = 'GET',
  studentId = '',
  body?: object
): Promise<T> {
  const headers: Record<string, string> = {
    'Content-Type': 'application/json'
  };

  if (studentId) headers['X-Student-Id'] = studentId;

  const response = await fetch('/api' + path, {
    method,
    headers,
    body: body ? JSON.stringify(body) : undefined
  });

  if (!response.ok) {
    const error = await response.json().catch(() => ({}));
    throw new Error(error.message || error.title || `HTTP ${response.status}`);
  }

  if (response.status === 204) return undefined as T;

  return response.json();
}

function App() {
  const [role, setRole] = useState<'student' | 'admin'>('student');
  const [classes, setClasses] = useState<SchoolClass[]>([]);
  const [holds, setHolds] = useState<Hold[]>([]);
  const [studentId, setStudentId] = useState(localStorage.getItem('studentId') || '');
  const [studentInput, setStudentInput] = useState(studentId);
  const [className, setClassName] = useState('');
  const [seats, setSeats] = useState(30);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [busy, setBusy] = useState(false);
  const [loading, setLoading] = useState(true);
  const [revision, setRevision] = useState(0);
  const [now, setNow] = useState(Date.now());

  useEffect(() => {
    const timer = setInterval(() => setNow(Date.now()), 1000);
    return () => clearInterval(timer);
  }, []);

  useEffect(() => {
    let active = true;

    async function refresh() {
      try {
        const list = await api<SchoolClass[]>('/classes');
        const history = studentId
          ? await api<Hold[]>('/me/holds', 'GET', studentId)
          : [];

        if (active) {
          setClasses(list);
          setHolds(history);
          setLoading(false);
        }
      } catch (e) {
        if (active) {
          setLoading(false);
          setError((e as Error).message);
        }
      }
    }

    refresh();
    const timer = setInterval(refresh, 4000);

    return () => {
      active = false;
      clearInterval(timer);
    };
  }, [studentId, revision]);

  async function run(action: () => Promise<unknown>, message: string) {
    setBusy(true);
    setError('');
    setSuccess('');

    try {
      await action();
      setSuccess(message);
      setRevision(value => value + 1);
    } catch (e) {
      setError((e as Error).message);
      setRevision(value => value + 1);
    } finally {
      setBusy(false);
    }
  }

  function activateStudent() {
    const id = studentInput.trim();

    if (!id || id.length > 100) {
      setError('Enter a valid student ID.');
      return;
    }

    localStorage.setItem('studentId', id);
    setHolds([]);
    setStudentId(id);
    setError('');
    setSuccess('Student ID selected.');
  }

  function countdown(expires: string) {
    const seconds = Math.max(0, Math.ceil(
      (new Date(expires).getTime() - now) / 1000
    ));

    return `${Math.floor(seconds / 60)}:${String(seconds % 60).padStart(2, '0')}`;
  }

  return (
    <>
      <header>
        <div className="brand">School Admission System</div>

        <nav>
          <button className={role === 'student' ? 'selected' : ''}
            onClick={() => setRole('student')}>Student portal</button>
          <button className={role === 'admin' ? 'selected' : ''}
            onClick={() => setRole('admin')}>Admin dashboard</button>
        </nav>
      </header>

      <main>
        {error && <div className="notice error">{error}</div>}
        {success && <div className="notice success">{success}</div>}
        {loading && <p>Loading admission information...</p>}

        {role === 'student' ? (
          <>
            <h1>Student admission</h1>

            <section className="panel">
              <h2>Student identification</h2>
              <form onSubmit={e => {
                e.preventDefault();
                activateStudent();
              }}>
                <input
                  placeholder="Enter your student ID"
                  value={studentInput}
                  maxLength={100}
                  onChange={e => setStudentInput(e.target.value)}
                  required
                />
                <button disabled={busy} type="submit">Continue</button>
              </form>
              {studentId && <p>Current student: <strong>{studentId}</strong></p>}
            </section>

            <h2>Available classes</h2>

            <div className="grid">
              {classes.map(c => (
                <article className="panel" key={c.id}>
                  <h2>{c.name}</h2>
                  <div className="seat-number">{c.availableSeats}</div>
                  <p>Available seats out of {c.totalSeats}</p>
                  <progress
                    value={c.totalSeats - c.availableSeats}
                    max={c.totalSeats}
                  />
                  <p>{c.heldSeats} held · {c.confirmedSeats} confirmed</p>
                  <button
                    disabled={!studentId || busy || c.availableSeats <= 0}
                    onClick={() => run(
                      () => api(`/classes/${c.id}/holds`, 'POST', studentId),
                      'Seat reserved successfully.'
                    )}
                  >
                    {c.availableSeats > 0 ? 'Reserve seat' : 'Class full'}
                  </button>
                </article>
              ))}
            </div>

            {!classes.length && !loading && <p>No classes available.</p>}

            <h2>My applications</h2>

            {!holds.length && <p>No applications yet.</p>}

            {holds.map(h => (
              <article className="panel application" key={h.holdId}>
                <div>
                  <strong>
                    {classes.find(c => c.id === h.classId)?.name || 'School class'}
                  </strong>
                  <p>Status: <span className={'status ' + h.status}>{h.status}</span></p>
                  {h.status === 'HELD' && (
                    <p>Time remaining: {countdown(h.expiresAt)}</p>
                  )}
                </div>

                {h.status === 'HELD' && (
                  <div className="actions">
                    <button disabled={busy || new Date(h.expiresAt).getTime() <= now}
                      onClick={() => run(
                        () => api(`/holds/${h.holdId}/confirm`, 'POST', studentId),
                        'Simulated payment successful. Admission confirmed.'
                      )}>
                      Simulate payment
                    </button>

                    <button className="secondary" disabled={busy}
                      onClick={() => run(
                        () => api(`/holds/${h.holdId}`, 'DELETE', studentId),
                        'Reservation cancelled.'
                      )}>
                      Cancel hold
                    </button>
                  </div>
                )}
              </article>
            ))}
          </>
        ) : (
          <>
            <h1>Admin dashboard</h1>

            <div className="grid summary">
              <div className="panel">Total classes<strong>{classes.length}</strong></div>
              <div className="panel">Total seats<strong>{classes.reduce((n, c) => n + c.totalSeats, 0)}</strong></div>
              <div className="panel">Confirmed admissions<strong>{classes.reduce((n, c) => n + c.confirmedSeats, 0)}</strong></div>
            </div>

            <section className="panel">
              <h2>Create a new class</h2>

              <form onSubmit={e => {
                e.preventDefault();
                run(async () => {
                  await api('/classes', 'POST', '', {
                    name: className.trim(),
                    totalSeats: seats
                  });
                  setClassName('');
                }, 'Class created successfully.');
              }}>
                <input placeholder="Class name" value={className}
                  onChange={e => setClassName(e.target.value)}
                  minLength={2} maxLength={100} required />

                <input type="number" min={1} max={10000}
                  value={seats} onChange={e => setSeats(Number(e.target.value))}
                  required aria-label="Total seats" />

                <button disabled={busy} type="submit">Create class</button>
              </form>
            </section>

            <section className="panel table-wrap">
              <h2>Class management</h2>
              <table>
                <thead>
                  <tr>
                    <th>Class</th><th>Total seats</th><th>Held</th>
                    <th>Confirmed</th><th>Available</th>
                  </tr>
                </thead>
                <tbody>
                  {classes.map(c => (
                    <tr key={c.id}>
                      <td>{c.name}</td><td>{c.totalSeats}</td>
                      <td>{c.heldSeats}</td><td>{c.confirmedSeats}</td>
                      <td>{c.availableSeats}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </section>
          </>
        )}
      </main>
    </>
  );
}

createRoot(document.getElementById('root')!).render(<App />);
