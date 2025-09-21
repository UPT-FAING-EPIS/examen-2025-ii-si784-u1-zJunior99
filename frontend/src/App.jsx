import React from 'react';
import { BrowserRouter as Router, Route, Switch } from 'react-router-dom';
import Home from './pages/Home';
import Login from './pages/Login';
import Register from './pages/Register';
import BetsHistory from './pages/BetsHistory';
import Balance from './pages/Balance';
import EventList from './components/EventList';
import EventDetail from './components/EventDetail';
import BetForm from './components/BetForm';
import UserPanel from './components/UserPanel';
import AdminPanel from './components/AdminPanel';

const App = () => {
  return (
    <Router>
      <Switch>
        <Route path="/" exact component={Home} />
        <Route path="/login" component={Login} />
        <Route path="/register" component={Register} />
        <Route path="/bets-history" component={BetsHistory} />
        <Route path="/balance" component={Balance} />
        <Route path="/events" component={EventList} />
        <Route path="/event/:id" component={EventDetail} />
        <Route path="/bet" component={BetForm} />
        <Route path="/user-panel" component={UserPanel} />
        <Route path="/admin-panel" component={AdminPanel} />
      </Switch>
    </Router>
  );
};

export default App;