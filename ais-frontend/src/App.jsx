import { useState } from 'react';
import Login from './components/Login';
import Layout from './components/Layout';
import AdminDashboard from './components/AdminDashboard';
import { TeacherDashboard, DepartmentHeadDashboard } from './components/OtherDashboards';

export default function App() {
    const [user, setUser] = useState(null);

    const handleLoginSuccess = (userData) => setUser(userData);
    const handleLogout = () => setUser(null);

    if (!user) {
        return <Login onLoginSuccess={handleLoginSuccess} />;
    }

    return (
        <Layout user={user} onLogout={handleLogout}>
            {user.role === 'Admin' && <AdminDashboard />}
            {user.role === 'Teacher' && <TeacherDashboard user={user} />}
            {user.role === 'DepartmentHead' && <DepartmentHeadDashboard user={user} />}
        </Layout>
    );
}
