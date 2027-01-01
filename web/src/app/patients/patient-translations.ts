const en = {
  'patients.title': 'Patients',
  'patients.desc': 'List of registered patients',
  'patients.add': 'New patient',
  'patients.create': 'Create patient',
  'patients.edit': 'Edit patient',
  'patients.bloodType': 'Blood type',
  'patients.emergencyContactName': 'Emergency contact',
  'patients.emergencyContactPhone': 'Emergency contact phone',
  'patients.allergies': 'Allergies',
  'patients.allergyStatus': 'Does the patient have any allergies?',
  'patients.allergyUnknown': 'Unknown',
  'patients.allergyNo': 'No',
  'patients.allergyYes': 'Yes',
  'patients.listLoading': 'Loading patients...',
  'patients.listEmpty': 'There are no patients yet',
};

const es: Record<keyof typeof en, string> = {
  'patients.title': 'Pacientes',
  'patients.desc': 'Lista de pacientes registrados',
  'patients.add': 'Nuevo paciente',
  'patients.create': 'Crear paciente',
  'patients.edit': 'Editar paciente',
  'patients.bloodType': 'Grupo sanguíneo',
  'patients.emergencyContactName': 'Contacto de emergencia',
  'patients.emergencyContactPhone': 'Teléfono del contacto de emergencia',
  'patients.allergies': 'Alergias',
  'patients.allergyStatus': '¿El paciente tiene alergias?',
  'patients.allergyUnknown': 'No se sabe',
  'patients.allergyNo': 'No',
  'patients.allergyYes': 'Sí',
  'patients.listLoading': 'Cargando pacientes...',
  'patients.listEmpty': 'Aún no hay pacientes',
};

export const patientTranslations = { en, es };
