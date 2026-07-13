using CleanTeeth.Application.Exceptions;
using CleanTeeth.Domain.Entities;
using CleanTeeth.Domain.Enums;
using CleanTeeth.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanTeeth.Tests.Domain.Entities
{
    [TestClass]
    public class AppointmentTests
    {
        private Guid _patientId = Guid.NewGuid();
        private Guid _dentistId = Guid.NewGuid();
        private Guid _dentalOfficeId = Guid.NewGuid();
        private TimeInterval _timeInterval = new(DateTime.Now.AddDays(1), DateTime.Now.AddDays(2));
     
        [TestMethod]
        public void Constructor_ValidAppointment_StatusIsScheduled()
        {
            Appointment appointment = new(_patientId, _dentistId, _dentalOfficeId, _timeInterval);
            Assert.AreEqual(appointment.PatientId, _patientId);
            Assert.AreEqual(appointment.DentistId, _dentistId);
            Assert.AreEqual(appointment.DentalOfficeId, _dentalOfficeId);
            Assert.AreEqual(appointment.TimeInterval, _timeInterval);
            Assert.AreEqual(AppointmentStatus.Scheduled, appointment.Status);
            Assert.AreNotEqual(appointment.Id, Guid.Empty);
        }
        [TestMethod]
        [ExpectedException(typeof(BusinessException))]
        public void Constructor_StartTimeInThePast_Throws()
        {
            TimeInterval interval = new(DateTime.Now.AddDays(-1), DateTime.Now.AddDays(2));
            Appointment appointment = new(_patientId, _dentistId, _dentalOfficeId, interval);
        }

        [TestMethod]
        public void Cancel_CancellingAppointment_ChangeStatusToCancelled()
        {
            Appointment appointment = new(_patientId, _dentistId, _dentalOfficeId, _timeInterval);
            appointment.Cancel();
            Assert.AreEqual(AppointmentStatus.Cancelled, appointment.Status);
        }
        
        [TestMethod]
        [ExpectedException(typeof(BusinessException))]
        public void Cancel_CancellingAppointment_ThrowsIfStatusNotScheduled()
        {
            Appointment appointment = new(_patientId, _dentistId, _dentalOfficeId, _timeInterval);
            appointment.Cancel();
            appointment.Cancel();
        }
        [TestMethod]
        public void Complete_CompletingAppointment_ChangeStatusToCompleted()
        {
            Appointment appointment = new(_patientId, _dentistId, _dentalOfficeId, _timeInterval);
            appointment.Complete();
            Assert.AreEqual(AppointmentStatus.Completed, appointment.Status);
        }
        [TestMethod]
        [ExpectedException(typeof(BusinessException))]
        public void Complete_CompleteingAppointment_ThrowsIfStatusNotScheduled()
        {
            Appointment appointment = new(_patientId, _dentistId, _dentalOfficeId, _timeInterval);
            appointment.Complete();
            appointment.Complete();
        }
    }
}
